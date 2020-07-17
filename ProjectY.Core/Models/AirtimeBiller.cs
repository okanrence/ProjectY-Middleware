using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    [Serializable]
    public class AirtimeBiller : BaseModel
    {
        public string PaymentCode { get; set; }
        public string Name { get; set; }
    }
}
