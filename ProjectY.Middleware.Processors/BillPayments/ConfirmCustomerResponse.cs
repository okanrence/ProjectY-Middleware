using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.ConfirmCustomer
{
    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "Response", Namespace = "", IsNullable = false)]
    public  class ConfirmCustomerResponse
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
        public string BillerId { get; set; }
        public string PaymentCode { get; set; }
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string ProductName { get; set; }
        public decimal LastTransactionAmount { get; set; }
        public bool IsAmountFixed { get; set; }

    }


}
