using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace project_heelmeesters.Server.Services
{
    public class PasswordService
    {
        public string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password,
                salt,
                KeyDerivationPrf.HMACSHA256,
                10000,
                32
            ));

            return $"{Convert.ToBase64String(salt)}.{hashed}";
        }

        public bool Verify(string password, string storedHash)
        {
            var parts = storedHash.Split('.');

            var salt = Convert.FromBase64String(parts[0]);
            var hash = parts[1];

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password,
                salt,
                KeyDerivationPrf.HMACSHA256,
                10000,
                32
            ));

            return hashed == hash;
        }
    }
}
