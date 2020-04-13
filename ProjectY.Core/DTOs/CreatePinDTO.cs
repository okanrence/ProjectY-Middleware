using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CreatePinDTO
    {
        public NewPinDTO NewPin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (!NewPin.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }
    }
}
