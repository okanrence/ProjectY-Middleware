using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Transfer : BaseModel
    {
        public long UserId { get; set; }
        public string SourceAccountNumber { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }
        public string ServerReference { get; set; }
        public TransferStatus TransferStatus { get; set; }
        public string ErrorCode { get; set; }
        public TransferType TransferType { get; set; }
        public TransferMode TransferMode { get; set; }
        public bool IsMultiple { get; set; } = false;
    }

    public enum TransferStatus
    {
        Pending = 1,
        Started,
        Successful,
        Failed
    }

    public enum TransferType
    {
        IntraBankTransfer = 1,
        InterBankTransfer,
        SelfTransfer
    }

    public enum TransferMode
    {
        Instant = 1,
        Scheduled
    }
}
