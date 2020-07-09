using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Core.BillPayments.PaymentItems
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "SearchCriteria", Namespace = "", IsNullable = false)]
    public  class GetPaymentItemsRequest : BaseRequest
    {
        public string BillerId { get; set; }
    }

}
