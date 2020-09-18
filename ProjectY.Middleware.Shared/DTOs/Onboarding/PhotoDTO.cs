using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class PhotoDTO
    {
        public string Username { get; set; }
        public DocumentDTO Photo { get; set; }

        public bool IsValid(out string sourceModel)
        {
           
            if (string.IsNullOrEmpty(Username))
            {
                sourceModel = "Username";
                return false;
            }
            if (!Photo.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }
    }
}
