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
        // Mở kết nối tới file SQLite (bật PRAGMA foreign_keys = ON)
        private SqliteConnection GetConnection() => Database.OpenConnection();

        // Xác thực đăng nhập theo Username (phân biệt hoa/thường) và mật khẩu (PBKDF2/SHA-256)
        public User? Authenticate(string username, string password)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Username, Password, Role, FullName
                FROM Users
                WHERE Username = $username
                LIMIT 1";
            cmd.Parameters.AddWithValue("$username", username);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            int id = reader.GetInt32(0);
            string storedUsername = reader.GetString(1);
            string storedPassword = reader.GetString(2);
            string role = reader.GetString(3);
            string fullName = reader.GetString(4);
            reader.Close();

            if (!PasswordHelper.Verify(password, storedPassword))
                return null;

            // Tự động nâng cấp hash cũ (SHA-256 không salt) lên PBKDF2 + random salt
            if (!PasswordHelper.IsPbkdf2Hashed(storedPassword))
            {
                using var upgradeCmd = conn.CreateCommand();
                upgradeCmd.CommandText = "UPDATE Users SET Password = $pwd WHERE Id = $id";
                upgradeCmd.Parameters.AddWithValue("$pwd", PasswordHelper.Hash(password));
                upgradeCmd.Parameters.AddWithValue("$id", id);
                upgradeCmd.ExecuteNonQuery();
            }

            return new User
            {
                Id = id,
                Username = storedUsername,
                Role = role,
                FullName = fullName,
            };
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
                cmd.CommandText = "UPDATE Users SET Password = $password WHERE Username = $username";
                cmd.Parameters.AddWithValue("$password", PasswordHelper.EnsureHashed(newPassword));
                cmd.Parameters.AddWithValue("$username", username.Trim());

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Đổi mật khẩu cho user theo Id
        public bool ChangePasswordById(int userId, string newPassword)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Users SET Password = $password WHERE Id = $id";
                cmd.Parameters.AddWithValue("$password", PasswordHelper.EnsureHashed(newPassword));
                cmd.Parameters.AddWithValue("$id", userId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Xóa user theo Id (giữ nguyên khóa chính, không đánh lại ID)
        public bool DeleteUser(int id)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Users WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", id);
                return cmd.ExecuteNonQuery() > 0;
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
