using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    [Serializable]
    public class BillerProductDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string BillerName { get; set; }
        public string ConsumerIdField { get; set; }
        public string Code { get; set; }
        public int BillerType { get; set; }
        public decimal ItemFee { get; set; }
        public decimal Amount { get; set; }
        public string BillerId { get; set; }
        public string BillerCategoryId { get; set; }
        public int CurrencyCode { get; set; }
        public string CurrencySymbol { get; set; }
        public int ItemCurrencyCode { get; set; }
        public string ItemCurrencySymbol { get; set; }
        public bool IsAmountFixed { get; set; }
        public int SortOrder { get; set; }
        public int PictureId { get; set; }
        public string PictureGuid { get; set; }
        public string ProductCode { get; set; }
        public int AmountType { get; set; }
        public string FormBuilder { get; set; }

    }

}
