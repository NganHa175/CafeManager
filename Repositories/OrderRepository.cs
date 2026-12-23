using CafeManagement.Data;
using CafeManagement.Models;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Repositories
{
    public class OrderRepository
    {
        public Order? GetOpenOrderByTable(int tableId)
        {
            using var connection = Database.OpenConnection();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, TableId, COALESCE(TableName, ''), UserId, CreatedAt, PaidAt, Status, TotalAmount,
                       DiscountPercent, DiscountAmount, CashGiven, PaymentMethod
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
                TableId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                TableName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                UserId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                CreatedAt = DateTime.TryParse(reader.GetString(4), out var dt) ? dt : DateTime.Now,
                PaidAt = !reader.IsDBNull(5) && DateTime.TryParse(reader.GetString(5), out var paid) ? paid : null,
                Status = reader.GetString(6),
                TotalAmount = reader.GetInt64(7),
                DiscountPercent = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                DiscountAmount = reader.IsDBNull(9) ? 0 : reader.GetInt64(9),
                CashGiven = reader.IsDBNull(10) ? null : reader.GetInt64(10),
                PaymentMethod = reader.IsDBNull(11) ? "Cash" : reader.GetString(11),
            };
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var list = new List<OrderItem>();
            using var connection = Database.OpenConnection();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, OrderId, MenuItemId, MenuItemName, Price, Quantity, Note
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
                    MenuItemId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    MenuItemName = reader.GetString(3),
                    Price = reader.GetInt64(4),
                    Quantity = reader.GetInt32(5),
                    Note = reader.IsDBNull(6) ? "" : reader.GetString(6),
                });
            }
            return list;
        }

        public int AddItemToTable(int tableId, MenuItem menuItem, int quantity, int userId = 0, string note = "")
        {
            if (quantity <= 0) return 0;
            string cleanNote = note?.Trim() ?? "";

            using var connection = Database.OpenConnection();
            using var tx = connection.BeginTransaction();

            int orderId = FindOpenOrderId(connection, tx, tableId);
            if (orderId == 0)
            {
                using var createCmd = connection.CreateCommand();
                createCmd.Transaction = tx;
                createCmd.CommandText = @"
                    INSERT INTO Orders (TableId, UserId, CreatedAt, Status, TotalAmount)
                    VALUES (@tableId, @userId, @createdAt, 'Open', 0);
                    SELECT last_insert_rowid();
                ";
                createCmd.Parameters.AddWithValue("@tableId", tableId);
                createCmd.Parameters.AddWithValue("@userId", userId > 0 ? userId : DBNull.Value);
                createCmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                orderId = Convert.ToInt32(createCmd.ExecuteScalar());

                SetTableStatus(connection, tx, tableId, "Occupied");
            }

            // Chỉ gộp số lượng nếu trùng cả món và ghi chú; khác ghi chú sẽ tách thành dòng riêng
            using var checkItemCmd = connection.CreateCommand();
            checkItemCmd.Transaction = tx;
            checkItemCmd.CommandText = @"
                SELECT Id, Quantity
                FROM OrderItems
                WHERE OrderId = @orderId AND MenuItemId = @menuItemId AND COALESCE(Note, '') = @note
                LIMIT 1
            ";
            checkItemCmd.Parameters.AddWithValue("@orderId", orderId);
            checkItemCmd.Parameters.AddWithValue("@menuItemId", menuItem.Id);
            checkItemCmd.Parameters.AddWithValue("@note", cleanNote);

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
                    INSERT INTO OrderItems (OrderId, MenuItemId, MenuItemName, Price, Quantity, Note)
                    VALUES (@orderId, @menuItemId, @name, @price, @qty, @note)
                ";
                insertItemCmd.Parameters.AddWithValue("@orderId", orderId);
                insertItemCmd.Parameters.AddWithValue("@menuItemId", menuItem.Id);
                insertItemCmd.Parameters.AddWithValue("@name", menuItem.Name);
                insertItemCmd.Parameters.AddWithValue("@price", menuItem.Price);
                insertItemCmd.Parameters.AddWithValue("@qty", quantity);
                insertItemCmd.Parameters.AddWithValue("@note", cleanNote);
                insertItemCmd.ExecuteNonQuery();
            }

            RecalculateOrderTotal(connection, tx, orderId);
            tx.Commit();
            return orderId;
        }

        public void UpdateItemQuantity(int orderId, int tableId, int orderItemId, int newQuantity)
        {
            using var connection = Database.OpenConnection();
            using var tx = connection.BeginTransaction();

            if (newQuantity <= 0)
            {
                using var existsCmd = connection.CreateCommand();
                existsCmd.Transaction = tx;
                existsCmd.CommandText = "SELECT COUNT(*) FROM OrderItems WHERE Id = @id AND OrderId = @orderId";
                existsCmd.Parameters.AddWithValue("@id", orderItemId);
                existsCmd.Parameters.AddWithValue("@orderId", orderId);
                if ((long)(existsCmd.ExecuteScalar() ?? 0) == 0)
                {
                    tx.Commit();
                    return;
                }

                using var countCmd = connection.CreateCommand();
                countCmd.Transaction = tx;
                countCmd.CommandText = "SELECT COUNT(*) FROM OrderItems WHERE OrderId = @orderId";
                countCmd.Parameters.AddWithValue("@orderId", orderId);
                long totalItems = (long)(countCmd.ExecuteScalar() ?? 0);

                // Nếu là dòng món cuối cùng: không xóa dòng món, hủy mềm đơn và giữ nguyên TotalAmount
                if (totalItems <= 1)
                {
                    string tableName = GetTableName(connection, tx, tableId);
                    using var cancelOrderCmd = connection.CreateCommand();
                    cancelOrderCmd.Transaction = tx;
                    cancelOrderCmd.CommandText = @"
                        UPDATE Orders
                        SET Status = 'Cancelled',
                            TableName = CASE WHEN @tableName != '' THEN @tableName ELSE TableName END
                        WHERE Id = @orderId AND Status = 'Open'
                    ";
                    cancelOrderCmd.Parameters.AddWithValue("@tableName", tableName);
                    cancelOrderCmd.Parameters.AddWithValue("@orderId", orderId);
                    cancelOrderCmd.ExecuteNonQuery();

                    SetTableStatus(connection, tx, tableId, "Empty");
                    tx.Commit();
                    return;
                }

                using var deleteItemCmd = connection.CreateCommand();
                deleteItemCmd.Transaction = tx;
                deleteItemCmd.CommandText = "DELETE FROM OrderItems WHERE Id = @id AND OrderId = @orderId";
                deleteItemCmd.Parameters.AddWithValue("@id", orderItemId);
                deleteItemCmd.Parameters.AddWithValue("@orderId", orderId);
                deleteItemCmd.ExecuteNonQuery();

                RecalculateOrderTotal(connection, tx, orderId);
                tx.Commit();
                return;
            }

            using (var updateCmd = connection.CreateCommand())
            {
                updateCmd.Transaction = tx;
                updateCmd.CommandText = "UPDATE OrderItems SET Quantity = @qty WHERE Id = @id AND OrderId = @orderId";
                updateCmd.Parameters.AddWithValue("@qty", newQuantity);
                updateCmd.Parameters.AddWithValue("@id", orderItemId);
                updateCmd.Parameters.AddWithValue("@orderId", orderId);
                updateCmd.ExecuteNonQuery();
            }

            RecalculateOrderTotal(connection, tx, orderId);
            tx.Commit();
        }

        public void CheckoutOrder(
            int orderId,
            int tableId,
            int userId = 0,
            long? cashGiven = null,
            string paymentMethod = "Cash",
            int discountPercent = 0,
            int maxDiscountPercent = 100)
        {
            using var connection = Database.OpenConnection();
            using var tx = connection.BeginTransaction();

            int effectiveMax = Math.Clamp(maxDiscountPercent, 0, 100);
            int clampedDiscount = Math.Clamp(discountPercent, 0, effectiveMax);
            long subtotal = RecalculateOrderTotal(connection, tx, orderId);
            long discountAmount = (long)Math.Round(subtotal * (clampedDiscount / 100.0), MidpointRounding.AwayFromZero);
            long finalTotal = Math.Max(0, subtotal - discountAmount);
            long effectiveCash = cashGiven ?? finalTotal;
            string method = string.IsNullOrWhiteSpace(paymentMethod) ? "Cash" : paymentMethod;
            string tableName = GetTableName(connection, tx, tableId);

            using var payCmd = connection.CreateCommand();
            payCmd.Transaction = tx;
            payCmd.CommandText = @"
                UPDATE Orders
                SET Status = 'Paid',
                    TableName = CASE WHEN @tableName != '' THEN @tableName ELSE TableName END,
                    PaidAt = @paidAt,
                    TotalAmount = @total,
                    DiscountPercent = @discPct,
                    DiscountAmount = @discAmt,
                    CashGiven = @cashGiven,
                    PaymentMethod = @method,
                    UserId = CASE WHEN @userId IS NOT NULL THEN @userId ELSE UserId END
                WHERE Id = @orderId
            ";
            payCmd.Parameters.AddWithValue("@tableName", tableName);
            payCmd.Parameters.AddWithValue("@paidAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            payCmd.Parameters.AddWithValue("@total", finalTotal);
            payCmd.Parameters.AddWithValue("@discPct", clampedDiscount);
            payCmd.Parameters.AddWithValue("@discAmt", discountAmount);
            payCmd.Parameters.AddWithValue("@cashGiven", effectiveCash);
            payCmd.Parameters.AddWithValue("@method", method);
            payCmd.Parameters.AddWithValue("@userId", userId > 0 ? userId : DBNull.Value);
            payCmd.Parameters.AddWithValue("@orderId", orderId);
            payCmd.ExecuteNonQuery();

            SetTableStatus(connection, tx, tableId, "Empty");
            tx.Commit();
        }

        // Hủy mềm (đổi trạng thái sang Cancelled để lưu vết kiểm toán, không xóa cứng khỏi DB)
        public void CancelOrder(int orderId, int tableId)
        {
            using var connection = Database.OpenConnection();
            using var tx = connection.BeginTransaction();

            string tableName = GetTableName(connection, tx, tableId);

            using var cancelOrderCmd = connection.CreateCommand();
            cancelOrderCmd.Transaction = tx;
            cancelOrderCmd.CommandText = @"
                UPDATE Orders
                SET Status = 'Cancelled',
                    TableName = CASE WHEN @tableName != '' THEN @tableName ELSE TableName END
                WHERE Id = @orderId AND Status = 'Open'
            ";
            cancelOrderCmd.Parameters.AddWithValue("@tableName", tableName);
            cancelOrderCmd.Parameters.AddWithValue("@orderId", orderId);
            cancelOrderCmd.ExecuteNonQuery();

            SetTableStatus(connection, tx, tableId, "Empty");
            tx.Commit();
        }

        public bool TransferOrMergeOrder(int sourceOrderId, int sourceTableId, int targetTableId)
        {
            if (sourceTableId == targetTableId) return false;

            using var connection = Database.OpenConnection();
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
                var sourceItems = new List<(int Id, int MenuItemId, int Quantity, string Note)>();
                using (var readCmd = connection.CreateCommand())
                {
                    readCmd.Transaction = tx;
                    readCmd.CommandText = "SELECT Id, COALESCE(MenuItemId, 0), Quantity, COALESCE(Note, '') FROM OrderItems WHERE OrderId = @orderId";
                    readCmd.Parameters.AddWithValue("@orderId", sourceOrderId);
                    using var reader = readCmd.ExecuteReader();
                    while (reader.Read())
                    {
                        sourceItems.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetString(3)));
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
                            WHERE OrderId = @targetOrderId
                              AND COALESCE(MenuItemId, 0) = @menuItemId
                              AND COALESCE(Note, '') = @note
                            LIMIT 1
                        ";
                        findCmd.Parameters.AddWithValue("@targetOrderId", targetOrderId);
                        findCmd.Parameters.AddWithValue("@menuItemId", src.MenuItemId);
                        findCmd.Parameters.AddWithValue("@note", src.Note);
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

            using var updateOrderCmd = connection.CreateCommand();
            updateOrderCmd.Transaction = tx;
            updateOrderCmd.CommandText = "UPDATE Orders SET TotalAmount = @total WHERE Id = @orderId";
            updateOrderCmd.Parameters.AddWithValue("@total", total);
            updateOrderCmd.Parameters.AddWithValue("@orderId", orderId);
            updateOrderCmd.ExecuteNonQuery();

            return total;
        }

        private static string GetTableName(SqliteConnection connection, SqliteTransaction tx, int tableId)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "SELECT TableName FROM CafeTables WHERE Id = @id LIMIT 1";
            cmd.Parameters.AddWithValue("@id", tableId);
            return cmd.ExecuteScalar()?.ToString() ?? "";
        }

        private static void SetTableStatus(SqliteConnection connection, SqliteTransaction tx, int tableId, string status)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE CafeTables SET Status = @status WHERE Id = @id";
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", tableId);
            cmd.ExecuteNonQuery();
        }
    }
}
