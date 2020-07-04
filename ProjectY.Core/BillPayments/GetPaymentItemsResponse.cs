using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Core.BillPayments.PaymentItems
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "Response", Namespace = "", IsNullable = false)]
    public  class GetPaymentItemsResponse
    {
        public bool IsSuccessful()
        {
            return ResponseCode == 9000;
        }
        public int ResponseCode { get; set; }
        public PaymentItemList PaymentItemList { get; set; }
    }

    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    public partial class PaymentItemList
    {
        public PaymentItem[] PaymentItem { get; set; }

        [XmlAttribute]
        public int TotalAvailable { get; set; }
       
    }

    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    public partial class PaymentItem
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
