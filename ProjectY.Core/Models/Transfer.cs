using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Transfer
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string SourceAccountNumber { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }
        public long ServerReference { get; set; }
        public TransferStatus TransferStatus { get; set; }
        public string ErrorCode { get; set; }
        public TransferType TransferType { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public enum TransferStatus
    {
        Started = 1,
        Successful,
        Failed
    }

    public enum TransferType
    {
        IntraBankTransfer = 1,
        InterBankTransfer,
        SelfTransfer
    }
}
