using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CreateComplaintRequestDTO 
    {
        public string AccountNumber { get; set; }
        public string BankUsed { get; set; }
        public string CardVariant { get; set; }
        public string CategoryName { get; set; }
        public string Channel { get; set; }
        public string ChannelName { get; set; }
        public string ComplaintType { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
        public string EChannelMedium { get; set; }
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
        public string RequestedService { get; set; }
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
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            if (string.IsNullOrEmpty(AccountNumber))
            {
                problemSource = "Account Number";
                return false;
            }
            if (string.IsNullOrEmpty(CategoryName))
            {
                problemSource = "Category Name";
                return false;
            }
            if (CategoryName == CategoryNameEnum.Cards.ToString() && !string.IsNullOrEmpty(CardVariant))
            {
                problemSource = "Card Variant";
                return false;
            }
            if (string.IsNullOrEmpty(Channel))
            {
                problemSource = "Channel";
                return false;
            }
            if (string.IsNullOrEmpty(ComplaintType))
            {
                problemSource = "Complaint Type";
                return false;
            }
            if (HasFinancialImplication && string.IsNullOrEmpty(Currency))
            {
                problemSource = "Currency";
                return false;
            }
            if (string.IsNullOrEmpty(Description))
            {
                problemSource = "Description";
                return false;
            }
            if (string.IsNullOrEmpty(EChannelMedium))
            {
                problemSource = "E-Channel-Medium";
                return false;
            }
            if (string.IsNullOrEmpty(PetitionersPrayer))
            {
                problemSource = "Petitioners Prayer";
                return false;
            }
            if (string.IsNullOrEmpty(PreferredCommChannel))
            {
                problemSource = "Preferred Communication Channel";
                return false;
            }
            if (!string.IsNullOrEmpty(BankUsed) && BankUsed.ToLower() == "firstbank" && string.IsNullOrEmpty(FirstBankBranchCode))
            {
                problemSource = "First bank branch code";
                return false;
            }
            if (!string.IsNullOrEmpty(BankUsed) && BankUsed.ToLower() == "firstbank" && string.IsNullOrEmpty(FirstBankBranchName))
            {
                problemSource = "First bank branch name";
                return false;
            }
            if (!string.IsNullOrEmpty(BankUsed) && BankUsed.ToLower() != "firstbank" && string.IsNullOrEmpty(OtherBankName))
            {
                problemSource = "Channel";
                return false;
            }
            if (TransactionAmount < 0)
            {
                problemSource = "Transaction Amount";
                return false;
            }
            if (MultipleTransactions && (TransactionAmount1 < 0 || TransactionAmount2 < 0 || TransactionAmount3 <0))
            {
                problemSource = "All Transactions Amount required";
                return false;
            }
            if (HasFinancialImplication && string.IsNullOrEmpty(TransactionDate))
            {
                problemSource = "Transaction Date";
                return false;
            }
            if ((EChannelMedium == EChannelMediumEnum.OnlineBanking.ToString() || EChannelMedium == EChannelMediumEnum.FirstMobile.ToString() || 
                EChannelMedium == EChannelMediumEnum.USSD.ToString()) && string.IsNullOrEmpty(RequestedService))
            {
                problemSource = "Requested Service";
                return false;
            }
            if (RequestedService == RequestedServiceEnum.BillsPayment.ToString() && string.IsNullOrEmpty(PayCategory))
            {
                problemSource = "PayCategory";
                return false;
            }            
            if (RequestedService == RequestedServiceEnum.BillsPayment.ToString() && string.IsNullOrEmpty(SmartCardNumber))
            {
                problemSource = "SmartCard Number";
                return false;
            }
            if (RequestedService == RequestedServiceEnum.Transfer.ToString() && string.IsNullOrEmpty(ReceiversAccountNumber))
            {
                problemSource = "Receivers Account Number";
                return false;
            }
            if (RequestedService == RequestedServiceEnum.Transfer.ToString() && string.IsNullOrEmpty(ReceiversName))
            {
                problemSource = "Receivers Name";
                return false;
            }
            if (RequestedService == RequestedServiceEnum.Transfer.ToString() && string.IsNullOrEmpty(RecipientBank))
            {
                problemSource = "Receivers Bank";
                return false;
            }

            return true;
        }
    }

    public enum CategoryNameEnum
    {
        EChannel = 1,
        DispenseError,
        Cards,
        Services
    }

    public enum ComplaintTypeEnum
    {
        Complaint = 1,
        Suggestion,
        Inquiry,
        ServiceRequest,
        ComplimentOrFeedback
    }

    public enum PriorityEnum
    {
        High = 1,
        Normal,
        Low
    }

    public enum RequestedServiceEnum
    {
        AirtimePurchase, BillsPayment, Transfer
    }

    public enum EChannelMediumEnum
    {
        OnlineBanking = 1,
        InternetBanking, FirstMobile, ATM, USSD, POSorWeb
    }

    public enum PayCategoryEnum
    {
        CABLETVBILLS = 1,
        INTERNETSERVICES, LCCPAYMENTS, MOBILEMONEY, MOBILERECHARGE, VFLGLOBALSERVICES, DSTV, PHCN, AERO, ARIK, SLIMTRADER, WAKANOW,
        FIRS, UTILITY, LOCALTOLLPAYMENT, TRANSPORT, TRAVEL, TELECOM, TV
    }
}
