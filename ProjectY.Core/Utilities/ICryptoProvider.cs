using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface ICryptoProvider
    {
        string GenerateSalt();
        string GenerateHash(string input, string salt);
        bool AreEqual(string plainText, string hashedText, string salt);
    }
}
