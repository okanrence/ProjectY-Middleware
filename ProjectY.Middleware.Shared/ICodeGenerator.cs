using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface ICodeGenerator
    {
        Task<string> GenerateAsync(int length);

    }
}
