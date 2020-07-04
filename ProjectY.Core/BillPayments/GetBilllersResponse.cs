using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Core.BillPayments.Billers
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName ="Response", Namespace = "", IsNullable = false)]
    public class BillersResponse
    {
        public bool IsSuccessful()
        {
            return ResponseCode == 9000;
        }
        public int ResponseCode { get; set; }
        public BillerList BillerList { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class BillerList
    {
        public Category[] Category { get; set; }

        [XmlAttribute]
        public int TotalAvailable { get; set; }
    }


    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Category
    {

        public Biller[] Biller { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
       
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class Biller
    {
        public int Id { get; set; }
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
