using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    [Serializable]
    public class OtherBankDTO
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }
}
