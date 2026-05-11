using System;
using System.Security.Cryptography;
using System.Text;

namespace OrderTrack.Infrastructure
{
    public static class PasswordHelper
    {
        public static string GenerateSalt()
        {
            var saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            return BitConverter.ToString(saltBytes).Replace("-", "").ToLowerInvariant();
        }

        public static string HashPassword(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(salt + password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        public static bool VerifyPassword(string input, string salt, string storedHash)
        {
            return HashPassword(input, salt).Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
