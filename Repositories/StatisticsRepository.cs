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
                            COALESCE(t.TableName, 'Bàn #' || o.TableId) AS [Tên Bàn], 
                            o.TotalAmount AS [Tổng Tiền], 
                            COALESCE(o.PaidAt, o.CreatedAt) AS [Ngày Thanh Toán]
                        FROM Orders o
                        LEFT JOIN CafeTables t ON o.TableId = t.Id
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
                        SELECT MenuItemName AS [Tên Món], Quantity AS [SL],
                               Price AS [Đơn Giá], (Price * Quantity) AS [Thành Tiền]
                        FROM OrderItems
                        WHERE OrderId = $orderId
                        ORDER BY Id ASC";

                    cmd.Parameters.AddWithValue("$orderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public DataTable GetTopSellingItems(DateTime fromDate, DateTime toDate, int limit = 5)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqliteConnection(Database.ConnectionString))
            {
                connection.Open();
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
            }
            return dt;
        }

        public DataTable GetDailyRevenue(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqliteConnection(Database.ConnectionString))
            {
                connection.Open();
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
            }
            return dt;
        }
    }
}