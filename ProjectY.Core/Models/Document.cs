using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Document
    {
        public long Id { get; set; }
        public string Note { get; set; }
        public string Path { get; set; }
        public string IdNumber { get; set; }
        public DateTime? IssuanceDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DocumentType Type { get; set; }
        public string Reference { get; set; }
        public long UserId { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public enum DocumentType
    {
        PICTURE,
        IDENTIFICATION,
        SIGNATURE
    }
}
