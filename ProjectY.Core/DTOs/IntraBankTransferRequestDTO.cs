using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class AuthenticatedTransferRequest : TransferRequest
    {
        public string Pin { get; set; }
        public string DestinationBankCode { get; set; }

        public new bool IsValid(out string problemSource)
        {

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            if (string.IsNullOrEmpty(DestinationBankCode))
            {
                problemSource = "Destination Bank Code";
                return false;
            }

            return base.IsValid(out problemSource);
        }
    }
}
