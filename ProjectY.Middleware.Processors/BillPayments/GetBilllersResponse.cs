using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.Billers
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "Response", Namespace = "", IsNullable = false)]
    public class GetBillersResponse : BaseResponse
    {
        public BillerList BillerList { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class BillerList
    {
        [XmlElement("Category")]
        public Category[] Categories { get; set; }

        [XmlAttribute]
        public int TotalAvailable { get; set; }
    }


    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Category
    {
        [XmlElement("Biller")]
        public Biller[] Biller { get; set; }

        [XmlAttribute]
        public string Id { get; set; }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlAttribute]
        public string Description { get; set; }

    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Biller
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Narration { get; set; }
        public string CustomerField1 { get; set; }
        public string CustomerField2 { get; set; }
        public string LogoUrl { get; set; }
        public decimal Surcharge { get; set; }
        public string CustomSectionUrl { get; set; }
        public int CurrencyCode { get; set; }
        public string CurrencySymbol { get; set; }
        public string QuickTellerSiteUrlName { get; set; }
        public string SupportEmail { get; set; }
    }
}
