using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    [Serializable]
    public class OtherBankDTO
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }
}
