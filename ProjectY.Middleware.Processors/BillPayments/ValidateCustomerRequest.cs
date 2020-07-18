using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.ValidateCustomer
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName ="ValidateCustomer", Namespace = "", IsNullable = false)]
    public partial class ValidateCustomerRequest
    {
        public string PaymentCode { get; set; }
        public string TerminalId { get; set; }
        public string CustomerId { get; set; }
        public bool WithDetails { get; set; }
    }


}
