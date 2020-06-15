using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class AuthenticatedTransferRequest : TransferRequestDTO
    {
        public AuthenticatedTransferRequest()
        {
            SaveBeneficiary = false;
        }
        public bool SaveBeneficiary { get; set; }
        public string Pin { get; set; }

        public new bool IsValid(out string problemSource)
        {

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            return base.IsValid(out problemSource);
        }
    }
}
