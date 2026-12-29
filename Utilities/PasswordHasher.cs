using System;
using System.Security.Cryptography;
using System.Text;

namespace NorionAdvisor.Utilities
{
    public static class PasswordHasher
    {
        private const string Prefix = "pbkdf2-sha256";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int DefaultIterations = 100_000;

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                DefaultIterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"{Prefix}${DefaultIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string? storedValue, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            if (storedValue.StartsWith(Prefix + "$", StringComparison.Ordinal))
            {
                string[] parts = storedValue.Split('$');
                if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations) || iterations < 10_000)
                {
                    return false;
                }

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length);

                bool valid = CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
                if (valid && iterations < DefaultIterations)
                {
                    needsRehash = true;
                }

                return valid;
            }

            // Backwards-compatible check for legacy unhashed records; triggers immediate rehash on login
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            byte[] storedBytes = Encoding.UTF8.GetBytes(storedValue);
            bool legacyMatch = inputBytes.Length == storedBytes.Length &&
                               CryptographicOperations.FixedTimeEquals(inputBytes, storedBytes);
            if (legacyMatch)
            {
                needsRehash = true;
            }

            return legacyMatch;
        }
    }
}
