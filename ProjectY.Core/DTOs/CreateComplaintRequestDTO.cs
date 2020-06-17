using ProjectY.Middleware.Core.ComplaintManagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CreateComplaintRequestDTO : CreateComplaintRequest
    {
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
            if (string.IsNullOrEmpty(ComplaintOrigin))
            {
                problemSource = "Complaint Origin";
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
            if (string.IsNullOrEmpty(Email))
            {
                problemSource = "Email";
                return false;
            }
            if (string.IsNullOrEmpty(PetitionersPrayer))
            {
                problemSource = "Petitioners Prayer";
                return false;
            }
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                problemSource = "Phone Number";
                return false;
            }
            if (string.IsNullOrEmpty(PreferredCommChannel))
            {
                problemSource = "Preferred Communication Channel";
                return false;
            }
            if (string.IsNullOrEmpty(Priority))
            {
                problemSource = "Priority";
                return false;
            }
            if (string.IsNullOrEmpty(Title))
            {
                problemSource = "Title";
                return false;
            }

            if (string.IsNullOrEmpty(SourceChannel))
            {
                problemSource = "Source Channel";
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

    public enum ComplaintOriginEnum 
    {
        ComplaintPortal = 6,
        FirstMobile,
        OnlineBanking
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

    public enum SourceChannelEnum
    {
        ATM = 1,
        POS, BRANCH, ONLINEBANKING,MOBILEBANKING, EMAIL, PHONEALL, SMS, CONTACTCENTER, LIVECHAT, USSD, QRCODE, FIRSTMONIE, KIOSK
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
