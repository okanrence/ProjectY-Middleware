using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Services
{
    public class CodeGenerator : ICodeGenerator
    {
        public async Task<string> GenerateAsync(int length)
        {
            var provider = new RNGCryptoServiceProvider();

            var container = new byte[4];
            var builder = new StringBuilder(length);
            for (int i = 1; i <= length; i++)
            {
                provider.GetBytes(container);
                var t = BitConverter.ToUInt16(container, 0);
                var result = (byte)(10 * t / (double)(UInt16.MaxValue + 1));
                builder.Append(result);
            }
            return builder.ToString();
        }
    }
}
