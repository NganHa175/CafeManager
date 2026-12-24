using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Repositories
{
    public class TableRepository
    {
        public List<CafeTable> GetAll()
        {
            var list = new List<CafeTable>();
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, TableName, Status FROM CafeTables";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CafeTable
                {
                    Id = reader.GetInt32(0),
                    TableName = reader.GetString(1),
                    Status = reader.GetString(2),
                });
            }
            return list;
        }

        public List<CafeTable> Search(string keyword)
        {
            var list = new List<CafeTable>();
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, TableName, Status 
                FROM CafeTables
                WHERE TableName LIKE @keyword
            ";
            cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CafeTable
                {
                    Id = reader.GetInt32(0),
                    TableName = reader.GetString(1),
                    Status = reader.GetString(2),
                });
            }
            return list;
        }

        public void Add(CafeTable table)
        {
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO CafeTables (TableName, Status)
                VALUES (@tablename, @status)
            ";
            cmd.Parameters.AddWithValue("@tablename", table.TableName);
            cmd.Parameters.AddWithValue("@status", table.Status);
            cmd.ExecuteNonQuery();
        }

        public void Update(CafeTable table)
        {
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE CafeTables 
                SET TableName    = @tablename,
                    Status       = @status
                WHERE Id = @id
            ";
            cmd.Parameters.AddWithValue("@id", table.Id);
            cmd.Parameters.AddWithValue("@tablename", table.TableName);
            cmd.Parameters.AddWithValue("@status", table.Status);
            cmd.ExecuteNonQuery();
        }

        public void Delete(CafeTable table)
        {
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM CafeTables WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", table.Id);
            cmd.ExecuteNonQuery();
        }

        public bool HasOpenOrder(int tableId)
        {
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Orders WHERE TableId = @id AND Status = 'Open'";
            cmd.Parameters.AddWithValue("@id", tableId);
            return (long)(cmd.ExecuteScalar() ?? 0) > 0;
        }

        public bool ExistsByName(string tableName, int excludeId = 0)
        {
            using var connection = Database.OpenConnection();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM CafeTables WHERE LOWER(TableName) = LOWER(@name) AND Id != @excludeId";
            cmd.Parameters.AddWithValue("@name", tableName.Trim());
            cmd.Parameters.AddWithValue("@excludeId", excludeId);
            return (long)(cmd.ExecuteScalar() ?? 0) > 0;
        }

        public List<(string ItemName, int Quantity, long Price, long Subtotal, string Note)> GetOpenOrderItemsByTable(int tableId)
        {
            var items = new List<(string, int, long, long, string)>();

            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
        SELECT
            oi.MenuItemName,
            oi.Quantity,
            oi.Price,
            (oi.Price * oi.Quantity),
            COALESCE(oi.Note, '')
        FROM OrderItems oi
        JOIN Orders o ON oi.OrderId = o.Id
        WHERE o.TableId = @tableId
          AND o.Status = 'Open'
        ORDER BY oi.Id ASC";

            cmd.Parameters.AddWithValue("@tableId", tableId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                items.Add((
                    reader.GetString(0),
                    reader.GetInt32(1),
                    reader.GetInt64(2),
                    reader.GetInt64(3),
                    reader.GetString(4)
                ));
            }

            return items;
        }
    }
}
