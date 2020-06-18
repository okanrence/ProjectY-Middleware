using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Complaint
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string AccountNumber { get; set; }
        public string BankUsed { get; set; }
        public string CardVariant { get; set; }
        public string CategoryName { get; set; }
        public string Channel { get; set; }
        public string ChannelName { get; set; }
        public string ComplaintOrigin { get; set; }
        public string ComplaintType { get; set; }
        public string CountryId { get; set; }
        public string Currency { get; set; }
        public string CustomerCIF { get; set; }
        public string CustomerName { get; set; }
        public string Description { get; set; }
        public string EChannelMedium { get; set; }
        public string Email { get; set; }
        public string FirstBankBranchCode { get; set; }
        public string FirstBankBranchName { get; set; }
        public string FirstMobileNumber { get; set; }
        public bool HasFinancialImplication { get; set; }
        public string Pan { get; set; }
        public string MobileNumber { get; set; }
        public string OtherBankName { get; set; }
        public string PayCategory { get; set; }
        public string PetitionersPrayer { get; set; }
        public string PhoneNumber { get; set; }
        public string PreferredCommChannel { get; set; }
        public string Priority { get; set; }
        public string ReceiversAccountNumber { get; set; }
        public string ReceiversName { get; set; }
        public string RecipientBank { get; set; }
        public string ReferenceID { get; set; }
        public string RequestedClosureDate { get; set; }
        public string RequestedService { get; set; }
        public string SmartCardNumber { get; set; }
        public string SourceChannel { get; set; }
        public string SourceEmail { get; set; }
        public string SourceMobile { get; set; }
        public string Title { get; set; }
        public bool MultipleTransactions { get; set; }
        public decimal TransactionAmount { get; set; }
        public decimal TransactionAmount1 { get; set; }
        public decimal TransactionAmount2 { get; set; }
        public decimal TransactionAmount3 { get; set; }
        public string TransactionDate { get; set; }
        public string Type { get; set; }
        public string RealTimeStatus { get; set; }
        public string RealTimeStatusReason { get; set; }
        public string StatusDescription { get; set; }
        public string TrackingNumber { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreationStatus { get; set; }
    }

    public enum ComplaintIsActive
    {
        Started = 1,
        Successful, Failed
    }

    public enum RealTimeStatusEnum
    {
        Active = 1, Canceled, Resolved
    }
}
