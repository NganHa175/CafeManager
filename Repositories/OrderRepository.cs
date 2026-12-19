using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Repositories
{
    public class OrderRepository
    {
        public Order? GetOpenOrderByTable(int tableId)
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, TableId, CreatedAt, Status, TotalAmount
                FROM Orders
                WHERE TableId = @tableId AND Status = 'Open'
                ORDER BY Id DESC
                LIMIT 1
            ";
            cmd.Parameters.AddWithValue("@tableId", tableId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Order
            {
                Id = reader.GetInt32(0),
                TableId = reader.GetInt32(1),
                CreatedAt = DateTime.TryParse(reader.GetString(2), out var dt) ? dt : DateTime.Now,
                Status = reader.GetString(3),
                TotalAmount = reader.GetInt64(4),
            };
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var list = new List<OrderItem>();
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, OrderId, MenuItemId, MenuItemName, Price, Quantity
                FROM OrderItems
                WHERE OrderId = @orderId
                ORDER BY Id ASC
            ";
            cmd.Parameters.AddWithValue("@orderId", orderId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    MenuItemId = reader.GetInt32(2),
                    MenuItemName = reader.GetString(3),
                    Price = reader.GetInt64(4),
                    Quantity = reader.GetInt32(5),
                });
            }
            return list;
        }

        public int AddItemToTable(int tableId, MenuItem menuItem, int quantity)
        {
            if (quantity <= 0) return 0;

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            using var tx = connection.BeginTransaction();

            int orderId = FindOpenOrderId(connection, tx, tableId);
            if (orderId == 0)
            {
                using var createCmd = connection.CreateCommand();
                createCmd.Transaction = tx;
                createCmd.CommandText = @"
                    INSERT INTO Orders (TableId, CreatedAt, Status, TotalAmount)
                    VALUES (@tableId, @createdAt, 'Open', 0);
                    SELECT last_insert_rowid();
                ";
                createCmd.Parameters.AddWithValue("@tableId", tableId);
                createCmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                orderId = Convert.ToInt32(createCmd.ExecuteScalar());

                SetTableStatus(connection, tx, tableId, "Occupied");
            }

            using var checkItemCmd = connection.CreateCommand();
            checkItemCmd.Transaction = tx;
            checkItemCmd.CommandText = @"
                SELECT Id, Quantity
                FROM OrderItems
                WHERE OrderId = @orderId AND MenuItemId = @menuItemId
                LIMIT 1
            ";
            checkItemCmd.Parameters.AddWithValue("@orderId", orderId);
            checkItemCmd.Parameters.AddWithValue("@menuItemId", menuItem.Id);

            int existingItemId = 0;
            int existingQty = 0;
            using (var reader = checkItemCmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    existingItemId = reader.GetInt32(0);
                    existingQty = reader.GetInt32(1);
                }
            }

            if (existingItemId > 0)
            {
                using var updateItemCmd = connection.CreateCommand();
                updateItemCmd.Transaction = tx;
                updateItemCmd.CommandText = "UPDATE OrderItems SET Quantity = @qty WHERE Id = @id";
                updateItemCmd.Parameters.AddWithValue("@qty", existingQty + quantity);
                updateItemCmd.Parameters.AddWithValue("@id", existingItemId);
                updateItemCmd.ExecuteNonQuery();
            }
            else
            {
                using var insertItemCmd = connection.CreateCommand();
                insertItemCmd.Transaction = tx;
                insertItemCmd.CommandText = @"
                    INSERT INTO OrderItems (OrderId, MenuItemId, MenuItemName, Price, Quantity)
                    VALUES (@orderId, @menuItemId, @name, @price, @qty)
                ";
                insertItemCmd.Parameters.AddWithValue("@orderId", orderId);
                insertItemCmd.Parameters.AddWithValue("@menuItemId", menuItem.Id);
                insertItemCmd.Parameters.AddWithValue("@name", menuItem.Name);
                insertItemCmd.Parameters.AddWithValue("@price", menuItem.Price);
                insertItemCmd.Parameters.AddWithValue("@qty", quantity);
                insertItemCmd.ExecuteNonQuery();
            }

            RecalculateOrderTotal(connection, tx, orderId);
            tx.Commit();
            return orderId;
        }

        public void UpdateItemQuantity(int orderId, int tableId, int orderItemId, int newQuantity)
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            using var tx = connection.BeginTransaction();

            if (newQuantity <= 0)
            {
                using var deleteItemCmd = connection.CreateCommand();
                deleteItemCmd.Transaction = tx;
                deleteItemCmd.CommandText = "DELETE FROM OrderItems WHERE Id = @id AND OrderId = @orderId";
                deleteItemCmd.Parameters.AddWithValue("@id", orderItemId);
                deleteItemCmd.Parameters.AddWithValue("@orderId", orderId);
                deleteItemCmd.ExecuteNonQuery();
            }
            else
            {
                using var updateCmd = connection.CreateCommand();
                updateCmd.Transaction = tx;
                updateCmd.CommandText = "UPDATE OrderItems SET Quantity = @qty WHERE Id = @id AND OrderId = @orderId";
                updateCmd.Parameters.AddWithValue("@qty", newQuantity);
                updateCmd.Parameters.AddWithValue("@id", orderItemId);
                updateCmd.Parameters.AddWithValue("@orderId", orderId);
                updateCmd.ExecuteNonQuery();
            }

            using var countCmd = connection.CreateCommand();
            countCmd.Transaction = tx;
            countCmd.CommandText = "SELECT COUNT(*) FROM OrderItems WHERE OrderId = @orderId";
            countCmd.Parameters.AddWithValue("@orderId", orderId);
            long remaining = (long)(countCmd.ExecuteScalar() ?? 0);

            if (remaining == 0)
            {
                using var deleteOrderCmd = connection.CreateCommand();
                deleteOrderCmd.Transaction = tx;
                deleteOrderCmd.CommandText = "DELETE FROM Orders WHERE Id = @orderId";
                deleteOrderCmd.Parameters.AddWithValue("@orderId", orderId);
                deleteOrderCmd.ExecuteNonQuery();

                SetTableStatus(connection, tx, tableId, "Empty");
            }
            else
            {
                RecalculateOrderTotal(connection, tx, orderId);
            }

            tx.Commit();
        }

        public void CheckoutOrder(int orderId, int tableId)
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            using var tx = connection.BeginTransaction();

            long total = RecalculateOrderTotal(connection, tx, orderId);

            using var payCmd = connection.CreateCommand();
            payCmd.Transaction = tx;
            payCmd.CommandText = @"
                UPDATE Orders
                SET Status = 'Paid',
                    CreatedAt = @paidAt,
                    TotalAmount = @total
                WHERE Id = @orderId
            ";
            payCmd.Parameters.AddWithValue("@paidAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            payCmd.Parameters.AddWithValue("@total", total);
            payCmd.Parameters.AddWithValue("@orderId", orderId);
            payCmd.ExecuteNonQuery();

            SetTableStatus(connection, tx, tableId, "Empty");
            tx.Commit();
        }

        public void CancelOrder(int orderId, int tableId)
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            using var tx = connection.BeginTransaction();

            using var delItemsCmd = connection.CreateCommand();
            delItemsCmd.Transaction = tx;
            delItemsCmd.CommandText = "DELETE FROM OrderItems WHERE OrderId = @orderId";
            delItemsCmd.Parameters.AddWithValue("@orderId", orderId);
            delItemsCmd.ExecuteNonQuery();

            using var delOrderCmd = connection.CreateCommand();
            delOrderCmd.Transaction = tx;
            delOrderCmd.CommandText = "DELETE FROM Orders WHERE Id = @orderId";
            delOrderCmd.Parameters.AddWithValue("@orderId", orderId);
            delOrderCmd.ExecuteNonQuery();

            SetTableStatus(connection, tx, tableId, "Empty");
            tx.Commit();
        }

        public bool TransferOrMergeOrder(int sourceOrderId, int sourceTableId, int targetTableId)
        {
            if (sourceTableId == targetTableId) return false;

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            using var tx = connection.BeginTransaction();

            int targetOrderId = FindOpenOrderId(connection, tx, targetTableId);
            bool isMerged = targetOrderId > 0 && targetOrderId != sourceOrderId;

            if (!isMerged)
            {
                using var moveCmd = connection.CreateCommand();
                moveCmd.Transaction = tx;
                moveCmd.CommandText = "UPDATE Orders SET TableId = @targetId WHERE Id = @orderId";
                moveCmd.Parameters.AddWithValue("@targetId", targetTableId);
                moveCmd.Parameters.AddWithValue("@orderId", sourceOrderId);
                moveCmd.ExecuteNonQuery();

                SetTableStatus(connection, tx, sourceTableId, "Empty");
                SetTableStatus(connection, tx, targetTableId, "Occupied");
            }
            else
            {
                var sourceItems = new List<(int Id, int MenuItemId, int Quantity)>();
                using (var readCmd = connection.CreateCommand())
                {
                    readCmd.Transaction = tx;
                    readCmd.CommandText = "SELECT Id, MenuItemId, Quantity FROM OrderItems WHERE OrderId = @orderId";
                    readCmd.Parameters.AddWithValue("@orderId", sourceOrderId);
                    using var reader = readCmd.ExecuteReader();
                    while (reader.Read())
                    {
                        sourceItems.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
                    }
                }

                foreach (var src in sourceItems)
                {
                    int targetItemId = 0;
                    int targetQty = 0;

                    using (var findCmd = connection.CreateCommand())
                    {
                        findCmd.Transaction = tx;
                        findCmd.CommandText = @"
                            SELECT Id, Quantity
                            FROM OrderItems
                            WHERE OrderId = @targetOrderId AND MenuItemId = @menuItemId
                            LIMIT 1
                        ";
                        findCmd.Parameters.AddWithValue("@targetOrderId", targetOrderId);
                        findCmd.Parameters.AddWithValue("@menuItemId", src.MenuItemId);
                        using var reader = findCmd.ExecuteReader();
                        if (reader.Read())
                        {
                            targetItemId = reader.GetInt32(0);
                            targetQty = reader.GetInt32(1);
                        }
                    }

                    if (targetItemId > 0)
                    {
                        using var mergeQtyCmd = connection.CreateCommand();
                        mergeQtyCmd.Transaction = tx;
                        mergeQtyCmd.CommandText = "UPDATE OrderItems SET Quantity = @qty WHERE Id = @id";
                        mergeQtyCmd.Parameters.AddWithValue("@qty", targetQty + src.Quantity);
                        mergeQtyCmd.Parameters.AddWithValue("@id", targetItemId);
                        mergeQtyCmd.ExecuteNonQuery();

                        using var delSrcItemCmd = connection.CreateCommand();
                        delSrcItemCmd.Transaction = tx;
                        delSrcItemCmd.CommandText = "DELETE FROM OrderItems WHERE Id = @id";
                        delSrcItemCmd.Parameters.AddWithValue("@id", src.Id);
                        delSrcItemCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        using var reassignCmd = connection.CreateCommand();
                        reassignCmd.Transaction = tx;
                        reassignCmd.CommandText = "UPDATE OrderItems SET OrderId = @targetOrderId WHERE Id = @id";
                        reassignCmd.Parameters.AddWithValue("@targetOrderId", targetOrderId);
                        reassignCmd.Parameters.AddWithValue("@id", src.Id);
                        reassignCmd.ExecuteNonQuery();
                    }
                }

                using (var delSourceOrderCmd = connection.CreateCommand())
                {
                    delSourceOrderCmd.Transaction = tx;
                    delSourceOrderCmd.CommandText = "DELETE FROM Orders WHERE Id = @orderId";
                    delSourceOrderCmd.Parameters.AddWithValue("@orderId", sourceOrderId);
                    delSourceOrderCmd.ExecuteNonQuery();
                }

                RecalculateOrderTotal(connection, tx, targetOrderId);
                SetTableStatus(connection, tx, sourceTableId, "Empty");
                SetTableStatus(connection, tx, targetTableId, "Occupied");
            }

            tx.Commit();
            return isMerged;
        }

        private static int FindOpenOrderId(SqliteConnection connection, SqliteTransaction tx, int tableId)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "SELECT Id FROM Orders WHERE TableId = @tableId AND Status = 'Open' ORDER BY Id DESC LIMIT 1";
            cmd.Parameters.AddWithValue("@tableId", tableId);
            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        private static long RecalculateOrderTotal(SqliteConnection connection, SqliteTransaction tx, int orderId)
        {
            using var sumCmd = connection.CreateCommand();
            sumCmd.Transaction = tx;
            sumCmd.CommandText = "SELECT COALESCE(SUM(Price * Quantity), 0) FROM OrderItems WHERE OrderId = @orderId";
            sumCmd.Parameters.AddWithValue("@orderId", orderId);
            long total = Convert.ToInt64(sumCmd.ExecuteScalar() ?? 0);

            using var updCmd = connection.CreateCommand();
            updCmd.Transaction = tx;
            updCmd.CommandText = "UPDATE Orders SET TotalAmount = @total WHERE Id = @orderId";
            updCmd.Parameters.AddWithValue("@total", total);
            updCmd.Parameters.AddWithValue("@orderId", orderId);
            updCmd.ExecuteNonQuery();

            return total;
        }

        private static void SetTableStatus(SqliteConnection connection, SqliteTransaction tx, int tableId, string status)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE CafeTables SET Status = @status WHERE Id = @tableId";
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@tableId", tableId);
            cmd.ExecuteNonQuery();
        }
    }
}
