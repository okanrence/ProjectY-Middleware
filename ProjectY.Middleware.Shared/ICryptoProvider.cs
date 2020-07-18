using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface ICryptoProvider
    {
        Task<string> GenerateSaltAsync();
        Task<string> GenerateHashAsync(string input, string salt);
        Task<bool> AreEqualAsync(string plainText, string hashedText, string salt);
    }
}
