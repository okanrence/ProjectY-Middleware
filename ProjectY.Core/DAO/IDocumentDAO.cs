using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IDocumentDAO : IBaseConnection
    {
        Task Add(Document document);
        Task Update(Document document);
        Task<Document> Find(string reference);
        Task<Document> Find(long customerId, DocumentType documentType);
        Task<bool> HasDocument(long customer_id, DocumentType documentType);
    }
}
