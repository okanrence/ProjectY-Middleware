using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Processors.BillPayments.PaymentAdvice
{

    [Serializable()]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class SendPaymentAdvice 
    {
        public decimal Amount { get; set; }
        public string TerminalId { get; set; }
        public string PaymentCode { get; set; }
        public string RequestReference { get; set; }
        public string SuspenseAccount { get; set; }
        public string CustomerAccountNumber { get; set; }
        public string CustomerId { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerEmail { get; set; }
        public string Narration { get; set; }
        [XmlArrayItem("Payload", IsNullable = true)]
        public Payload[] Payloads { get; set; }
        public BillPaymentHeader Header { get; set; }


        [Serializable()]
        [XmlType(AnonymousType = true)]
        public partial class Payload
        {
            public string name { get; set; }
            public string value { get; set; }

        }


        [Serializable()]
        [XmlType(AnonymousType = true)]
        public class BillPaymentHeader
        {
            public string AliasID { get; set; }
            public string RelationshipName { get; set; }
            public string TraceId { get; set; }

        }
    }
}