using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.ConfirmCustomer
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "SearchCriteria", Namespace = "", IsNullable = false)]
    public class ConfirmCustomerRequest
    {
        public string TerminalId { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerId { get; set; }
    }

}
