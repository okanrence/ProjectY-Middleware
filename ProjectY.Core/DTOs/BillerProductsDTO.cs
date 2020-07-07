using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class BillerProductsDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string BillerName { get; set; }
        public string ConsumerIdField { get; set; }
        public string Code { get; set; }
        public int BillerType { get; set; }
        public decimal ItemFee { get; set; }
        public decimal Amount { get; set; }
        public long BillerId { get; set; }
        public int BillerCategoryId { get; set; }
        public int CurrencyCode { get; set; }
        public string CurrencySymbol { get; set; }
        public int ItemCurrencyCode { get; set; }
        public string ItemCurrencySymbol { get; set; }
        public bool IsAmountFixed { get; set; }
        public int SortOrder { get; set; }
        public int PictureId { get; set; }
        public string PictureGuid { get; set; }
        public string PaymentCode { get; set; }
        public int AmountType { get; set; }
        public string FormBuilder { get; set; }

    }

}
