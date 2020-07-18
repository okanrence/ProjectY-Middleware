using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.PaymentAdvice
{
  
    
    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName ="Response", Namespace = "", IsNullable = false)]
    public class BillPaymentResponse : BaseResponse
    {      
        public string TransactionRef { get; set; }
        public string PaymentReference { get; set; }
        public int Status { get; set; }
        public string StatusMessage { get; set; }
        public string StatusDescription { get; set; }
        public string PaymentMethodReference { get; set; }
    }
}
