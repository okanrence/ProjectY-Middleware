using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class BeneficiariesDTO
    {
        public string AccountName { get; set; }
        public string AccountId { get; set; }
        public string Reference { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public long BillerId { get; set; }
        public string ProductCode { get; set; }
        public BeneficiaryType BeneficiaryType { get; set; }

    }


   
}
