using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Document : BaseModel
    {
        public string Note { get; set; }
        public string Path { get; set; }
        public string IdNumber { get; set; }
        public DateTime? IssuanceDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DocumentType Type { get; set; }
        public string Reference { get; set; }
        public long UserId { get; set; }
    }

    public enum DocumentType
    {
        PICTURE = 1,
        IDENTIFICATION,
        SIGNATURE
    }
}
