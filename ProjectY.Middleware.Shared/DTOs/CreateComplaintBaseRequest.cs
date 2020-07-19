using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CreateComplaintBaseRequest
    {
        public string AccountNumber { get; set; }
        public string BankUsed { get; set; }
        public string CardVariant { get; set; }
        public CategoryNameEnum CategoryName { get; set; }
        public string Channel { get; set; }
        public string ChannelName { get; set; }
        public ComplaintTypeEnum ComplaintType { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
        public EChannelMediumEnum EChannelMedium { get; set; }
        public string FirstBankBranchCode { get; set; }
        public string FirstBankBranchName { get; set; }
        public string FirstMobileNumber { get; set; }
        public bool HasFinancialImplication { get; set; }
        public string Pan { get; set; }
        public string OtherBankName { get; set; }
        public string PayCategory { get; set; }
        public string PetitionersPrayer { get; set; }
        public string PreferredCommChannel { get; set; }
        public string ReceiversAccountNumber { get; set; }
        public string ReceiversName { get; set; }
        public string RecipientBank { get; set; }
        public string ReferenceID { get; set; }
        public string RequestedClosureDate { get; set; }
        public RequestedServiceEnum RequestedService { get; set; }
        public string SmartCardNumber { get; set; }
        public string SourceEmail { get; set; }
        public string SourceMobile { get; set; }
        public bool MultipleTransactions { get; set; }
        public decimal TransactionAmount { get; set; }
        public decimal TransactionAmount1 { get; set; }
        public decimal TransactionAmount2 { get; set; }
        public decimal TransactionAmount3 { get; set; }
        public string TransactionDate { get; set; }
        public string Type { get; set; }
    }
}
