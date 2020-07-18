using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    [Serializable]
    public class AirtimeBillerResponse
    {
        public string PaymentCode { get; set; }
        public string Name { get; set; }
    }

}
