using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{

    public class AccountDetailsResponse : BaseResponse
    {
        public AccountInformation Account { get; set; }
    }

    public class AccountInformation
    {
        public string CustomerId { get; set; }
        public string AccountNumber { get; set; }
        public string CurrencyCode { get; set; }
        public decimal BookBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public string Product { get; set; }
        public string ProductCode { get; set; }
        public string AccountName { get; set; }
        public string BranchCode { get; set; }
        public string RelationshipManagerId { get; set; }
    }
}
