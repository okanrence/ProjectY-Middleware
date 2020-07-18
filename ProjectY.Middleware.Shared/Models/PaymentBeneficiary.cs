using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class PaymentBeneficiary
    {

        public long Id { get; set; }
        public long UserId { get; set; }
        public string AccountId { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public long BillerId { get; set; }
        public string ProductCode { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public string Reference { get; set; }
    }
}
