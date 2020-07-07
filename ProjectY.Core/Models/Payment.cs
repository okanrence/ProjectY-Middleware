using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Payment
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string SourceAccountNumber { get; set; }
        public string PaymentCode { get; set; }
        public long BillerId { get; set; }
        public string BillerName { get; set; }
        public string ProductName { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }
        public long ServerReference { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string ErrorCode { get; set; }
        public PaymentType PaymentType { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public enum PaymentStatus
    {
        Paid = 0,
        Pending,
        Failed,
        Reversed
    }

    public enum PaymentType
    {
        IntraBankTransfer = 1,
        InterBankTransfer,
        SelfTransfer,
        Airtime,
        BillPayment
    }
}
