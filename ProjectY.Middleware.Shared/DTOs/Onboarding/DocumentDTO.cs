using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class DocumentDTO
    {
        public string RawData { get; set; }
        public string Extension { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;
            if (string.IsNullOrEmpty(RawData))
            {
                sourceModel = "Data";
                return false;
            }
            if (string.IsNullOrEmpty(Extension))
            {
                sourceModel = "Extension";
                return false;
            }
            return true;
        }
    }
}
