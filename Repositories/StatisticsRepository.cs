using System;
using System.Data;
using Microsoft.Data.Sqlite;
using CafeManagement.Data;

namespace CafeManagement.Repositories
{
    public class StatisticsRepository
    {
        public DataTable GetPaidOrders(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqliteConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT
                            o.Id AS [Mã Đơn],
                            COALESCE(t.TableName, 'Bàn #' || COALESCE(o.TableId, 0)) AS [Tên Bàn],
                            COALESCE(u.FullName, '-') AS [Thu Ngân],
                            CASE
                                WHEN o.PaymentMethod = 'Transfer' THEN 'Chuyển khoản'
                                ELSE 'Tiền mặt'
                            END AS [Phương Thức],
                            COALESCE(o.DiscountAmount, 0) AS [Giảm Giá],
                            o.TotalAmount AS [Tổng Tiền],
                            COALESCE(o.PaidAt, o.CreatedAt) AS [Ngày Thanh Toán]
                        FROM Orders o
                        LEFT JOIN CafeTables t ON o.TableId = t.Id
                        LEFT JOIN Users u ON o.UserId = u.Id
                        WHERE o.Status = 'Paid'
                            AND date(COALESCE(o.PaidAt, o.CreatedAt))
                                BETWEEN date($from) AND date($to)
                        ORDER BY COALESCE(o.PaidAt, o.CreatedAt) DESC;";

                    cmd.Parameters.AddWithValue("$from", fromDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("$to", toDate.ToString("yyyy-MM-dd"));

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public DataTable GetOrderDetails(int orderId)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqliteConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT
                            p.ProductName AS [Tên Món],
                            od.Quantity AS [SL],
                            od.Price AS [Đơn Giá],
                            (od.Quantity * od.Price) AS [Thành Tiền],
                            COALESCE(od.Note, '') AS [Ghi Chú]
                        FROM OrderDetails od
                        JOIN Products p ON od.ProductId = p.Id
                        WHERE od.OrderId = $orderId;";

                    cmd.Parameters.AddWithValue("$orderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public (long? CashGiven, string PaymentMethod, string CashierName, int DiscountPercent, long DiscountAmount) GetOrderPrintInfo(int orderId)
        {
            using (var connection = new SqliteConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT
                            o.CashGiven,
                            COALESCE(o.PaymentMethod, 'Cash') AS PaymentMethod,
                            COALESCE(u.FullName, '-') AS CashierName,
                            COALESCE(o.DiscountPercent, 0) AS DiscountPercent,
                            COALESCE(o.DiscountAmount, 0) AS DiscountAmount
                        FROM Orders o
                        LEFT JOIN Users u ON o.UserId = u.Id
                        WHERE o.Id = $orderId;";

                    cmd.Parameters.AddWithValue("$orderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            long? cashGiven = reader.IsDBNull(0) ? (long?)null : reader.GetInt64(0);
                            string paymentMethod = reader.GetString(1);
                            string cashierName = reader.GetString(2);
                            int discountPercent = reader.GetInt32(3);
                            long discountAmount = reader.GetInt64(4);
                            return (cashGiven, paymentMethod, cashierName, discountPercent, discountAmount);
                        }
                    }
                }
            }
            return (null, "Cash", "-", 0, 0);
        }
    }
}