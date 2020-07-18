using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.Categories
{ 

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "Response", Namespace = "", IsNullable = false)]
    public class GetCategoriesResponse : BaseResponse
    {
        public CategoryList CategoryList { get; set; }
    }

    [Serializable()]
    [XmlType(AnonymousType = true)]
    public class CategoryList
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
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
