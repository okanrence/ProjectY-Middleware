using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface ICryptoProvider
    {
        Task<string> GenerateSalt();
        Task<string> GenerateHash(string input, string salt);
        Task<bool> AreEqual(string plainText, string hashedText, string salt);
    }
}
