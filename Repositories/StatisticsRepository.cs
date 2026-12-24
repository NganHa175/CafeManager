using System;
using System.Data;
using Microsoft.Data.Sqlite;
using CafeManagement.Data;

namespace CafeManagement.Repositories
{
    public sealed class OrderPrintInfo
    {
        public string TableName { get; set; } = "";
        public DateTime PaidAt { get; set; } = DateTime.Now;
        public long TotalAmount { get; set; }
        public long? CashGiven { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string CashierName { get; set; } = "";
        public int DiscountPercent { get; set; }
        public long DiscountAmount { get; set; }
    }

    public class StatisticsRepository
    {
        public DataTable GetPaidOrders(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            using (var connection = Database.OpenConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        o.Id AS [Mã Đơn],
                        COALESCE(NULLIF(TRIM(o.TableName), ''), t.TableName, 'Bàn đã xóa') AS [Tên Bàn],
                        COALESCE(u.FullName, '—') AS [Thu Ngân],
                        CASE WHEN o.PaymentMethod = 'Transfer' THEN 'Chuyển khoản' ELSE 'Tiền mặt' END AS [Phương Thức],
                        COALESCE(o.DiscountAmount, 0) AS [Giảm Giá],
                        o.TotalAmount AS [Tổng Tiền],
                        COALESCE(o.PaidAt, o.CreatedAt) AS [Ngày Thanh Toán]
                    FROM Orders o
                    LEFT JOIN CafeTables t ON o.TableId = t.Id
                    LEFT JOIN Users u ON o.UserId = u.Id
                    WHERE o.Status = 'Paid'
                      AND date(COALESCE(o.PaidAt, o.CreatedAt)) BETWEEN date($from) AND date($to)
                    ORDER BY COALESCE(o.PaidAt, o.CreatedAt) DESC";

                cmd.Parameters.AddWithValue("$from", fromDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$to", toDate.ToString("yyyy-MM-dd"));

                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        public DataTable GetOrderDetails(int orderId)
        {
            DataTable dt = new DataTable();
            using (var connection = Database.OpenConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT MenuItemName AS [Tên Món],
                           Quantity AS [SL],
                           Price AS [Đơn Giá],
                           (Price * Quantity) AS [Thành Tiền],
                           COALESCE(Note, '') AS [Ghi Chú]
                    FROM OrderItems
                    WHERE OrderId = $orderId
                    ORDER BY Id ASC";

                cmd.Parameters.AddWithValue("$orderId", orderId);

                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        public OrderPrintInfo? GetOrderPrintInfo(int orderId)
        {
            using var connection = Database.OpenConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    COALESCE(NULLIF(TRIM(o.TableName), ''), t.TableName, 'Bàn đã xóa'),
                    COALESCE(o.PaidAt, o.CreatedAt),
                    o.TotalAmount,
                    o.CashGiven,
                    COALESCE(o.PaymentMethod, 'Cash'),
                    COALESCE(u.FullName, ''),
                    COALESCE(o.DiscountPercent, 0),
                    COALESCE(o.DiscountAmount, 0)
                FROM Orders o
                LEFT JOIN CafeTables t ON o.TableId = t.Id
                LEFT JOIN Users u ON o.UserId = u.Id
                WHERE o.Id = $orderId
                LIMIT 1";

            cmd.Parameters.AddWithValue("$orderId", orderId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new OrderPrintInfo
            {
                TableName = reader.GetString(0),
                PaidAt = DateTime.TryParse(reader.GetString(1), out var dt) ? dt : DateTime.Now,
                TotalAmount = reader.GetInt64(2),
                CashGiven = reader.IsDBNull(3) ? null : reader.GetInt64(3),
                PaymentMethod = reader.IsDBNull(4) ? "Cash" : reader.GetString(4),
                CashierName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                DiscountPercent = reader.IsDBNull(6) ? 0 : reader.GetInt32(6),
                DiscountAmount = reader.IsDBNull(7) ? 0 : reader.GetInt64(7),
            };
        }

        public DataTable GetTopSellingItems(DateTime fromDate, DateTime toDate, int limit = 5)
        {
            DataTable dt = new DataTable();
            using (var connection = Database.OpenConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT oi.MenuItemName AS [Tên Món],
                           SUM(oi.Quantity) AS [Đã Bán],
                           SUM(oi.Price * oi.Quantity) AS [Doanh Thu]
                    FROM OrderItems oi
                    JOIN Orders o ON oi.OrderId = o.Id
                    WHERE o.Status = 'Paid'
                      AND date(COALESCE(o.PaidAt, o.CreatedAt)) BETWEEN date($from) AND date($to)
                    GROUP BY oi.MenuItemName
                    ORDER BY SUM(oi.Quantity) DESC
                    LIMIT $limit";

                cmd.Parameters.AddWithValue("$from", fromDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$to", toDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$limit", limit);

                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        public DataTable GetDailyRevenue(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            using (var connection = Database.OpenConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT date(COALESCE(PaidAt, CreatedAt)) AS [Ngay], SUM(TotalAmount) AS [DoanhThu]
                    FROM Orders
                    WHERE Status = 'Paid'
                      AND date(COALESCE(PaidAt, CreatedAt)) BETWEEN date($from) AND date($to)
                    GROUP BY date(COALESCE(PaidAt, CreatedAt))
                    ORDER BY date(COALESCE(PaidAt, CreatedAt)) ASC";

                cmd.Parameters.AddWithValue("$from", fromDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$to", toDate.ToString("yyyy-MM-dd"));

                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }
    }
}
