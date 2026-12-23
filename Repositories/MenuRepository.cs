using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Repositories
{
    public class MenuRepository
    {
        public List<MenuItem> GetAll()
        {
            var list = new List<MenuItem>();
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Price, Category, IsAvailable, ImagePath FROM MenuItems ORDER BY Category, Name";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(Read(reader));
            return list;
        }

        public List<MenuItem> Search(string keyword)
        {
            var list = new List<MenuItem>();
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Name, Price, Category, IsAvailable, ImagePath
                FROM MenuItems
                WHERE Name LIKE @kw OR Category LIKE @kw
                ORDER BY Category, Name
            ";
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(Read(reader));
            return list;
        }

        public List<string> GetCategories()
        {
            var list = new List<string>();
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT DISTINCT Category
                FROM MenuItems
                WHERE TRIM(Category) != ''
                ORDER BY Category
            ";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(reader.GetString(0));
            return list;
        }

        public void Add(MenuItem item)
        {
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable, ImagePath)
                VALUES (@name, @price, @category, @available, @imagePath)
            ";
            cmd.Parameters.AddWithValue("@name", item.Name);
            cmd.Parameters.AddWithValue("@price", item.Price);
            cmd.Parameters.AddWithValue("@category", item.Category);
            cmd.Parameters.AddWithValue("@available", item.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@imagePath", item.ImagePath ?? "");
            cmd.ExecuteNonQuery();
        }

        public void Update(MenuItem item)
        {
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE MenuItems
                SET Name        = @name,
                    Price       = @price,
                    Category    = @category,
                    IsAvailable = @available,
                    ImagePath   = @imagePath
                WHERE Id = @id
            ";
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.Parameters.AddWithValue("@name", item.Name);
            cmd.Parameters.AddWithValue("@price", item.Price);
            cmd.Parameters.AddWithValue("@category", item.Category);
            cmd.Parameters.AddWithValue("@available", item.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@imagePath", item.ImagePath ?? "");
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM MenuItems WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public bool ExistsByName(string name, int excludeId = 0)
        {
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM MenuItems WHERE LOWER(Name) = LOWER(@name) AND Id != @excludeId";
            cmd.Parameters.AddWithValue("@name", name.Trim());
            cmd.Parameters.AddWithValue("@excludeId", excludeId);
            return (long)(cmd.ExecuteScalar() ?? 0) > 0;
        }

        private static MenuItem Read(SqliteDataReader r) => new MenuItem
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Price = r.GetInt64(2),
            Category = r.GetString(3),
            IsAvailable = r.GetInt32(4) == 1,
            ImagePath = r.IsDBNull(5) ? "" : r.GetString(5),
        };
    }
}
