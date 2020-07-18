using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.Categories
{ 

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "Response", Namespace = "", IsNullable = false)]
    public class GetRevisionsResponse : BaseResponse
    {
        public string Revision { get; set; }
    }
}
