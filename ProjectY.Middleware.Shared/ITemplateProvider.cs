using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface ITemplateProvider
    {
        Task<string> GetContent(string location);
    }
}
