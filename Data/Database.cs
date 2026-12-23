using CafeManagement.Helpers;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Data
{
    public static class Database
    {
        private static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "cafe.db");

        public static string ConnectionString => $"Data Source={DbPath}";

        /// <summary>
        /// Mở kết nối SQLite và bật thực thi khóa ngoại (PRAGMA foreign_keys = ON).
        /// </summary>
        public static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return connection;
        }

        public static void Initialize()
        {
            using var connection = OpenConnection();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT    NOT NULL UNIQUE,
                    Password TEXT    NOT NULL,
                    Role     TEXT    NOT NULL DEFAULT 'Staff',
                    FullName TEXT    NOT NULL DEFAULT ''
                );
                CREATE TABLE IF NOT EXISTS MenuItems (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name        TEXT    NOT NULL,
                    Price       INTEGER NOT NULL DEFAULT 0,
                    Category    TEXT    NOT NULL DEFAULT '',
                    IsAvailable INTEGER NOT NULL DEFAULT 1,
                    ImagePath   TEXT    NOT NULL DEFAULT ''
                );
                CREATE TABLE IF NOT EXISTS CafeTables (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    TableName TEXT    NOT NULL,
                    Status    TEXT    NOT NULL DEFAULT 'Empty'
                );
                CREATE TABLE IF NOT EXISTS Orders (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    TableId         INTEGER,
                    TableName       TEXT    NOT NULL DEFAULT '',
                    UserId          INTEGER,
                    CreatedAt       TEXT    NOT NULL,
                    PaidAt          TEXT,
                    Status          TEXT    NOT NULL DEFAULT 'Open',
                    TotalAmount     INTEGER NOT NULL DEFAULT 0,
                    DiscountPercent INTEGER NOT NULL DEFAULT 0,
                    DiscountAmount  INTEGER NOT NULL DEFAULT 0,
                    CashGiven       INTEGER,
                    PaymentMethod   TEXT    NOT NULL DEFAULT 'Cash',
                    FOREIGN KEY (TableId) REFERENCES CafeTables(Id) ON DELETE SET NULL,
                    FOREIGN KEY (UserId)  REFERENCES Users(Id)      ON DELETE SET NULL
                );
                CREATE TABLE IF NOT EXISTS OrderItems (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderId      INTEGER NOT NULL,
                    MenuItemId   INTEGER,
                    MenuItemName TEXT    NOT NULL,
                    Price        INTEGER NOT NULL,
                    Quantity     INTEGER NOT NULL DEFAULT 1,
                    Note         TEXT    NOT NULL DEFAULT '',
                    FOREIGN KEY (OrderId)    REFERENCES Orders(Id)    ON DELETE CASCADE,
                    FOREIGN KEY (MenuItemId) REFERENCES MenuItems(Id) ON DELETE SET NULL
                );
            ";
            cmd.ExecuteNonQuery();

            EnsureSchemaColumns(connection);
            SeedDefaultUsers(connection);
            SeedDefaultTables(connection);
            SeedDefaultMenuItems(connection);
            BackfillOrderTableNames(connection);
            MigratePlaintextPasswords(connection);
            SyncTableStatuses(connection);
        }

        private static void EnsureSchemaColumns(SqliteConnection connection)
        {
            EnsureColumns(connection, "MenuItems", new[]
            {
                ("ImagePath", "ALTER TABLE MenuItems ADD COLUMN ImagePath TEXT NOT NULL DEFAULT ''"),
            });

            EnsureColumns(connection, "Orders", new[]
            {
                ("TableName", "ALTER TABLE Orders ADD COLUMN TableName TEXT NOT NULL DEFAULT ''"),
                ("UserId", "ALTER TABLE Orders ADD COLUMN UserId INTEGER"),
                ("PaidAt", "ALTER TABLE Orders ADD COLUMN PaidAt TEXT"),
                ("DiscountPercent", "ALTER TABLE Orders ADD COLUMN DiscountPercent INTEGER NOT NULL DEFAULT 0"),
                ("DiscountAmount", "ALTER TABLE Orders ADD COLUMN DiscountAmount INTEGER NOT NULL DEFAULT 0"),
                ("CashGiven", "ALTER TABLE Orders ADD COLUMN CashGiven INTEGER"),
                ("PaymentMethod", "ALTER TABLE Orders ADD COLUMN PaymentMethod TEXT NOT NULL DEFAULT 'Cash'"),
            });

            EnsureColumns(connection, "OrderItems", new[]
            {
                ("Note", "ALTER TABLE OrderItems ADD COLUMN Note TEXT NOT NULL DEFAULT ''"),
            });
        }

        private static void EnsureColumns(SqliteConnection connection, string tableName, (string Column, string Sql)[] migrations)
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = $"PRAGMA table_info({tableName})";
                using var reader = pragma.ExecuteReader();
                while (reader.Read())
                    existing.Add(reader.GetString(1));
            }

            foreach (var (col, sql) in migrations)
            {
                if (existing.Contains(col)) continue;
                using var alter = connection.CreateCommand();
                alter.CommandText = sql;
                alter.ExecuteNonQuery();
            }
        }

        private static void BackfillOrderTableNames(SqliteConnection connection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Orders
                SET TableName = COALESCE(
                    (SELECT t.TableName FROM CafeTables t WHERE t.Id = Orders.TableId),
                    ''
                )
                WHERE COALESCE(TRIM(TableName), '') = ''
                  AND TableId IS NOT NULL
                  AND EXISTS (SELECT 1 FROM CafeTables t WHERE t.Id = Orders.TableId);
            ";
            cmd.ExecuteNonQuery();
        }

        private static void MigratePlaintextPasswords(SqliteConnection connection)
        {
            var toMigrate = new List<(int Id, string Password)>();
            using (var selectCmd = connection.CreateCommand())
            {
                selectCmd.CommandText = "SELECT Id, Password FROM Users";
                using var reader = selectCmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string pwd = reader.GetString(1);
                    if (!PasswordHelper.IsHashed(pwd))
                        toMigrate.Add((id, pwd));
                }
            }

            foreach (var item in toMigrate)
            {
                using var updateCmd = connection.CreateCommand();
                updateCmd.CommandText = "UPDATE Users SET Password = @pwd WHERE Id = @id";
                updateCmd.Parameters.AddWithValue("@pwd", PasswordHelper.Hash(item.Password));
                updateCmd.Parameters.AddWithValue("@id", item.Id);
                updateCmd.ExecuteNonQuery();
            }
        }

        private static void SyncTableStatuses(SqliteConnection connection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE CafeTables
                SET Status = CASE
                    WHEN EXISTS (
                        SELECT 1 FROM Orders o
                        WHERE o.TableId = CafeTables.Id AND o.Status = 'Open'
                    ) THEN 'Occupied'
                    ELSE 'Empty'
                END;
            ";
            cmd.ExecuteNonQuery();
        }

        // Chỉ seed tài khoản mặc định khi bảng Users hoàn toàn rỗng (lần khởi tạo đầu tiên)
        private static void SeedDefaultUsers(SqliteConnection connection)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Users";
            if ((long)(check.ExecuteScalar() ?? 0) > 0) return;

            using var insert = connection.CreateCommand();
            insert.CommandText = @"
                INSERT INTO Users (Username, Password, Role, FullName)
                VALUES
                    ('admin', @adminPwd, 'Admin', 'Quản trị viên'),
                    ('staff', @staffPwd, 'Staff', 'Nhân viên thu ngân')
            ";
            insert.Parameters.AddWithValue("@adminPwd", PasswordHelper.Hash("admin123"));
            insert.Parameters.AddWithValue("@staffPwd", PasswordHelper.Hash("staff123"));
            insert.ExecuteNonQuery();
        }

        private static void SeedDefaultTables(SqliteConnection connection)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM CafeTables";
            if ((long)(check.ExecuteScalar() ?? 0) > 0) return;

            using var insert = connection.CreateCommand();
            insert.CommandText = @"
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 1', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 2', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 3', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 4', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 5', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 6', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 7', 'Empty');
                INSERT INTO CafeTables (TableName, Status) VALUES ('Bàn 8', 'Empty');
            ";
            insert.ExecuteNonQuery();
        }

        private static void SeedDefaultMenuItems(SqliteConnection connection)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM MenuItems";
            if ((long)(check.ExecuteScalar() ?? 0) > 0) return;

            using var insert = connection.CreateCommand();
            insert.CommandText = @"
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Cà phê đen',     25000, 'Cà phê',   1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Cà phê sữa',     30000, 'Cà phê',   1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Cappuccino',      45000, 'Cà phê',   1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Latte',           45000, 'Cà phê',   1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Trà xanh',        30000, 'Trà',      1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Trà sữa',         45000, 'Trà',      1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Sinh tố xoài',    50000, 'Sinh tố',  1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Nước cam',        40000, 'Nước ép',  1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Bánh croissant',  35000, 'Bánh',     1);
                INSERT INTO MenuItems (Name, Price, Category, IsAvailable) VALUES ('Cheesecake',      55000, 'Bánh',     1);
            ";
            insert.ExecuteNonQuery();
        }
    }
}
