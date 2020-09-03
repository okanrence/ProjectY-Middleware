using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{


    public class TransactionDetailsResponse : BaseResponse
    {
        public ICollection<Transactiondetail> TransactionDetails { get; set; }
    }

    public class Transactiondetail
    {
        public int SerialNo { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string TranId { get; set; }
        public string TranSerialNo { get; set; }
        public string PartTranType { get; set; }
        public int TranAmount { get; set; }
        public string TranParticular { get; set; }
        public object InstrumentNumber { get; set; }
        public string TranType { get; set; }
        public string TranRemarks { get; set; }
        public DateTime TranDate { get; set; }
        public DateTime ValueDate { get; set; }
        public object InstrumentType { get; set; }
        public string ReferenceNumber { get; set; }
        public string TranCurrencyCode { get; set; }
        public string ReferenceCurrencyCode { get; set; }
        public string TranParticular2 { get; set; }
    }

}
