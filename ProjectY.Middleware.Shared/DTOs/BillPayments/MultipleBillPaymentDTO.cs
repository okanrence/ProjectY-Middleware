using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class MultipleBillPaymentDTO : BillPaymentRequest
    {
        public bool SaveBeneficiary { get; set; }

    }
}
