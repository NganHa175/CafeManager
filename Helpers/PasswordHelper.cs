using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Helpers
{
    public static class PasswordHelper
    {
        private const string Pbkdf2Prefix = "pbkdf2$";
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return $"{Pbkdf2Prefix}{Convert.ToHexString(salt).ToLowerInvariant()}${Convert.ToHexString(key).ToLowerInvariant()}";
        }

        public static bool IsPbkdf2Hashed(string? value)
        {
            if (string.IsNullOrEmpty(value) || !value.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
                return false;

            string[] parts = value.Split('$');
            return parts.Length == 3
                && parts[1].Length == SaltSize * 2
                && parts[2].Length == KeySize * 2
                && IsHex(parts[1])
                && IsHex(parts[2]);
        }

        public static bool IsLegacySha256(string? value)
            => !string.IsNullOrEmpty(value) && value.Length == 64 && IsHex(value);

        public static bool IsHashed(string? value)
            => IsPbkdf2Hashed(value) || IsLegacySha256(value);

        public static string EnsureHashed(string password)
            => IsPbkdf2Hashed(password) ? password : Hash(password);

        public static bool Verify(string plainPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword))
                return false;

            if (IsPbkdf2Hashed(storedPassword))
            {
                string[] parts = storedPassword.Split('$');
                byte[] salt = Convert.FromHexString(parts[1]);
                byte[] expectedKey = Convert.FromHexString(parts[2]);
                byte[] actualKey = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(plainPassword),
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    expectedKey.Length);

                return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
            }

            if (IsLegacySha256(storedPassword))
            {
                byte[] legacyHash = SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
                byte[] inputHex = Encoding.UTF8.GetBytes(Convert.ToHexString(legacyHash).ToLowerInvariant());
                byte[] storedHex = Encoding.UTF8.GetBytes(storedPassword.ToLowerInvariant());
                return CryptographicOperations.FixedTimeEquals(inputHex, storedHex);
            }

            return string.Equals(plainPassword, storedPassword, StringComparison.Ordinal);
        }

        private static bool IsHex(string s)
        {
            foreach (char c in s)
            {
                bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!ok) return false;
            }
            return true;
        }
    }
}
