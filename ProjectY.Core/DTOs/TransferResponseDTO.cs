using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class TransferResponseDTO
    {
        public string SourceAccountId { get; set; }
        public string DestinationAccountId { get; set; }
        public string DestinationAccountName { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string DestinationBank { get; set; }
        public string TransferDate { get; set; }
       
    }
}
