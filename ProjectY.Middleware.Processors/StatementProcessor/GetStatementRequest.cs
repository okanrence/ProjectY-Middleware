using System;
namespace ProjectY.Middleware.Processors.StatementProcesor
{
    public class GetStatementRequest : BaseRequest
    {
        public GetStatementRequest(string countryID) : base(countryID)
        {
        }

        public string AccountNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool IsLetterHead { get; } = false;
    }
}
