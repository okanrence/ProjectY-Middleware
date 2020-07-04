using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Core.BillPayments.ValidateCustomer
{
  
    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName ="Response", Namespace = "", IsNullable = false)]
    public class ValidateCustomerResponse
    {
        public bool IsSuccessful()
        {
            return ResponseCode == 9000;
        }
        public int ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public Customer Customer { get; set; }
       
    }

    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Customer
    {
        public string PaymentCode { get; set; }
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public int Amount { get; set; }
        public bool IsAmountFixed { get; set; }
        public int AmountType { get; set; }
        public string AmountTypeDescription { get; set; }
        public Details Details { get; set; }

    }

    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Details
    {
        public string CustomerName { get; set; }
        public uint BasketId { get; set; }
        public string Address { get; set; }
       
    }
}
