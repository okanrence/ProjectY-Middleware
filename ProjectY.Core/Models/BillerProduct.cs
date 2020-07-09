using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class BillerProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string BillerName { get; set; }
        public string ConsumerIdField { get; set; }
        public string Code { get; set; }
        public int BillerType { get; set; }
        public string BillerId { get; set; }
        public decimal ItemFee { get; set; }
        public decimal Amount { get; set; }
        public string BillerCategoryId { get; set; }
        public int CurrencyCode { get; set; }
        public bool IsAmountFixed { get; set; }
        public string PaymentCode { get; set; }
        public int AmountType { get; set; }
        public DateTime DateCreated { get; set; }

    }
}
