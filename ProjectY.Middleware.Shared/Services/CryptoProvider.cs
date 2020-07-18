using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Services
{
    public class CryptoProvider : ICryptoProvider
    {
        private const int HASH_LENGTH = 32, ITERATION_COUNT = 128;
        public async Task<bool> AreEqualAsync(string plainText, string hashedText, string salt)
        {
            return await GenerateHashAsync(plainText, salt) == hashedText;
        }

        public async Task<string> GenerateHashAsync(string input, string salt)
        {
            var generator = new Rfc2898DeriveBytes(input, Convert.FromBase64String(salt), ITERATION_COUNT);
            var hash = generator.GetBytes(HASH_LENGTH);
            return Convert.ToBase64String(hash);
        }

        public async Task<string> GenerateSaltAsync()
        {
            var salt = new byte[HASH_LENGTH];
            var provider = new RNGCryptoServiceProvider();
            provider.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }
    }
}

