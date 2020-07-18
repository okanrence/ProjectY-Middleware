using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    [Serializable]
    public class AirtimeBiller : BaseModel
    {
        public string PaymentCode { get; set; }
        public string Name { get; set; }
    }
}
