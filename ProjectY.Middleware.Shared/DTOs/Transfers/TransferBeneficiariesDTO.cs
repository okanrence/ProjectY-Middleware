using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BeneficiariesDTO
    {
        public string AccountName { get; set; }
        public string AccountId { get; set; }
        public string BankCode { get; set; }
        public string Reference { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public string BillerId { get; set; }
        public string ProductCode { get; set; }
        public BeneficiaryType BeneficiaryType { get; set; }

    }


   
}
