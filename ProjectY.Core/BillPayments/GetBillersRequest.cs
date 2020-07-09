using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Core.BillPayments.Billers
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "SearchCriteria", Namespace = "", IsNullable = false)]
    public class GetBillersRequest : BaseRequest
    {
       // public string BillerId { get; set; }
        public string CategoryId { get; set; }
       // public string BillerName { get; set; }
    }

}
