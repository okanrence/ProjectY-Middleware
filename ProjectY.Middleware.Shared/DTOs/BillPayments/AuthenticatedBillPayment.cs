using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AuthenticatedBillPayment : BillPaymentRequest
    {
        public string Pin { get; set; }
        public bool SaveBeneficiary { get; set; }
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
