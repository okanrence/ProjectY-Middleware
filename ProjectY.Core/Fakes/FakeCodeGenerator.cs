using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeCodeGenerator : ICodeGenerator
    {
        public Task<string> GenerateAsync(int length)
        {
            return Task.FromResult("123456");
        }
    }
}
