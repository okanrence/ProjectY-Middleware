using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Beneficiary : BaseModel
    {
        public long UserId { get; set; }
        public string AccountId { get; set; }
        public string AccountName { get; set; }
        public string BankCode { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string BillerId { get; set; }
        public string ProductCode { get; set; }
        public BeneficiaryType BeneficiaryType { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateUpdated { get; set; }
        public string Reference { get; set; }
    }

    public enum BeneficiaryType
    {
        Transfers = 1,
        BillPayments
    }
}
