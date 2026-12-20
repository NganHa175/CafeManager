using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using CafeManagement.Data;
using CafeManagement.Helpers;
using CafeManagement.Models;

namespace CafeManagement.Repositories
{
    public class UserRepository
    {
        // Mở kết nối tới file SQLite, trả về connection để các hàm khác dùng
        private SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(Database.ConnectionString);
            conn.Open();
            return conn;
        }

        // Lấy danh sách tất cả user từ database, sắp xếp theo Id tăng dần
        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Username, Password, Role, FullName FROM Users ORDER BY Id ASC";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Password = reader.GetString(2),
                            Role = reader.GetString(3),
                            FullName = reader.GetString(4)
                        });
                    }
                }
            }
            return list;
        }

        // Thêm user mới, trả về true nếu thành công, false nếu username đã tồn tại
        public bool AddUser(User user)
        {
            if (IsUsernameExists(user.Username)) return false;

            using (var conn = GetConnection())
            {
                // Đánh lại số thứ tự trước khi thêm để ID mới luôn nối tiếp 
                ReorderIds(conn);

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO Users (Username, Password, Role, FullName) 
                        VALUES ($username, $password, $role, $fullName)";

                    cmd.Parameters.AddWithValue("$username", user.Username.Trim());
                    cmd.Parameters.AddWithValue("$password", PasswordHelper.EnsureHashed(user.Password));
                    cmd.Parameters.AddWithValue("$role", user.Role);
                    cmd.Parameters.AddWithValue("$fullName", user.FullName);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Cập nhật thông tin user theo Id (giữ nguyên mật khẩu cũ nếu Password trống)
        public bool UpdateUser(User user)
        {
            if (IsUsernameTakenByOther(user.Username, user.Id)) return false;

            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                bool updatePassword = !string.IsNullOrWhiteSpace(user.Password);
                cmd.CommandText = updatePassword
                    ? @"UPDATE Users
                        SET Username = $username, Password = $password, FullName = $fullName, Role = $role
                        WHERE Id = $id"
                    : @"UPDATE Users
                        SET Username = $username, FullName = $fullName, Role = $role
                        WHERE Id = $id";

                cmd.Parameters.AddWithValue("$username", user.Username.Trim());
                if (updatePassword)
                    cmd.Parameters.AddWithValue("$password", PasswordHelper.EnsureHashed(user.Password));
                cmd.Parameters.AddWithValue("$fullName", user.FullName);
                cmd.Parameters.AddWithValue("$role", user.Role);
                cmd.Parameters.AddWithValue("$id", user.Id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Đổi mật khẩu cho user theo username
        public bool ChangePassword(string username, string newPassword)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Users SET Password = $password WHERE LOWER(Username) = LOWER($username)";
                cmd.Parameters.AddWithValue("$password", PasswordHelper.EnsureHashed(newPassword));
                cmd.Parameters.AddWithValue("$username", username.Trim());

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Xóa user theo Id
        public bool DeleteUser(int id)
        {
            using (var conn = GetConnection())
            {
                bool deleted = false;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Users WHERE Id = $id";
                    cmd.Parameters.AddWithValue("$id", id);
                    deleted = cmd.ExecuteNonQuery() > 0;
                }

                // Sau khi xóa xong, đánh lại toàn bộ ID 
                if (deleted) ReorderIds(conn);
                return deleted;
            }
        }

        // Hàm tự động sắp xếp lại ID liên tục và reset bộ đếm SQLite
        private void ReorderIds(SqliteConnection conn)
        {
            var ids = new List<int>();
            using (var selectCmd = conn.CreateCommand())
            {
                selectCmd.CommandText = "SELECT Id FROM Users ORDER BY Id ASC";
                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read()) ids.Add(reader.GetInt32(0));
                }
            }

            for (int i = 0; i < ids.Count; i++)
            {
                int newId = i + 1;
                if (ids[i] != newId)
                {
                    using (var updateCmd = conn.CreateCommand())
                    {
                        updateCmd.CommandText = "UPDATE Users SET Id = $newId WHERE Id = $oldId";
                        updateCmd.Parameters.AddWithValue("$newId", newId);
                        updateCmd.Parameters.AddWithValue("$oldId", ids[i]);
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }

            using (var seqCmd = conn.CreateCommand())
            {
                seqCmd.CommandText = "UPDATE sqlite_sequence SET seq = $maxId WHERE name = 'Users'";
                seqCmd.Parameters.AddWithValue("$maxId", ids.Count);
                seqCmd.ExecuteNonQuery();
            }
        }

        // Kiểm tra username đã có chưa
        private bool IsUsernameExists(string username)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE LOWER(Username) = LOWER($username)";
                cmd.Parameters.AddWithValue("$username", username.Trim());
                long count = (long)(cmd.ExecuteScalar() ?? 0);
                return count > 0;
            }
        }

        // Kiểm tra username đã thuộc về user khác chưa (tránh lỗi UNIQUE khi sửa)
        public bool IsUsernameTakenByOther(string username, int excludeId)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE LOWER(Username) = LOWER($username) AND Id != $id";
                cmd.Parameters.AddWithValue("$username", username.Trim());
                cmd.Parameters.AddWithValue("$id", excludeId);
                return (long)(cmd.ExecuteScalar() ?? 0) > 0;
            }
        }

        // Đếm số tài khoản Admin hiện có
        public long CountAdmins()
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE LOWER(Role) = 'admin'";
                return (long)(cmd.ExecuteScalar() ?? 0);
            }
        }
    }
}
