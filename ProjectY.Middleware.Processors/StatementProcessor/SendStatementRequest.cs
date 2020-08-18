using System;
namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class SendStatementRequest : BaseRequest
    {
        public SendStatementRequest(string countryID) : base(countryID)
        {
        }

        public string AccountNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string IsLetterHead { get; } = "N";
        public string Requester { get; set; }
        public int FormatTypeId { get; set; }
        public string Email { get; set; }
    }
}
