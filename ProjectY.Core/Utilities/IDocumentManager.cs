using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface IDocumentManager
    {
        Task<string> SaveDocument(string filePath, string fileName, string rawData); 
        Task<string> GetDocument(string file);

        Task<string> UpdateDocument(string fileName, string rawImage);

        Task RemoveDocument(string reference);

    }

}
