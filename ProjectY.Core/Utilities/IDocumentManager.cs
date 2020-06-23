using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface IDocumentManager
    {
        Task<string> SaveDocumentAsync(string filePath, string fileName, string rawData); 
        Task<string> GetDocumentAsync(string file);

        Task<string> UpdateDocumentAsync(string fileName, string rawImage);

        Task RemoveDocumentAsync(string reference);

    }

}
