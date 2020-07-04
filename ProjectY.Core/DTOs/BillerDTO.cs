using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class BillerDTO
    {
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
}
