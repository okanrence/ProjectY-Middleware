using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
  public  class WalletAccountDTO
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public AccountBalanceDTO Balance { get; set; }
        public string Currency { get; set; }
    }
}
