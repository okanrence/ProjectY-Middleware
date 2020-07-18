using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.PaymentItems
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "SearchCriteria", Namespace = "", IsNullable = false)]
    public  class GetPaymentItemsRequest 
    {
        public string TerminalId { get; set; }

        public string BillerId { get; set; }
    }

}
