using System;
namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class PdfStatementRequest : BaseRequest
    {
        public PdfStatementRequest(string countryID) : base(countryID)
        {
        }

        public string AccountNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int FormatTypeId { get; set; }
        public string IsLetterHead { get; } = "Y";
        public string Requester { get; set; }
    }
}
