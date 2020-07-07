using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Beneficiary
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string AccountId { get; set; }
        public string AccountName { get; set; }
        public string BankCode { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public long BillerId { get; set; }
        public string ProductCode { get; set; }
        public BeneficiaryType BeneficiaryType { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public string Reference { get; set; }
    }

    public enum BeneficiaryType
    {
        Transfers = 1,
        BillPayments
    }
}
