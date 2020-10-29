using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
   
    public class TransactionDetailsDTO
    {
       // public string SourceAccountNumber { get; set; }
        public string DestinationAcountNumber { get; set; }
        public string DestinationAccountName { get; set; }
        public string BankName { get; set; }
        public decimal Amount { get; set; }
        public DateTime TranDate { get; set; }
        public string Narration { get; set; }
        public string ReferenceNumber { get; set; }
        public string Currency { get; set; }
    }

}
