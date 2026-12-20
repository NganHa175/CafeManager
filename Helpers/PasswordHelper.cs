using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool IsHashed(string? value)
        {
            if (string.IsNullOrEmpty(value) || value.Length != 64)
                return false;

            foreach (char c in value)
            {
                bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!isHex) return false;
            }
            return true;
        }

        public static string EnsureHashed(string password)
            => IsHashed(password) ? password.ToLowerInvariant() : Hash(password);

        public static bool Verify(string plainPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword))
                return false;

            if (IsHashed(storedPassword))
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(Hash(plainPassword));
                byte[] storedBytes = Encoding.UTF8.GetBytes(storedPassword.ToLowerInvariant());
                return CryptographicOperations.FixedTimeEquals(inputBytes, storedBytes);
            }

            return string.Equals(plainPassword, storedPassword, StringComparison.Ordinal);
        }
    }
}
