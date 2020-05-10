using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class AccountDetailsDTO : AccountBalanceDTO
    {
        public string AccountName { get; set; }
    }
}
