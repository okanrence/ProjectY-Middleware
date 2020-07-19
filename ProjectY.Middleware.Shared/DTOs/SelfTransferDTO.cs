using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class SelfTransferDTO : BaseTransferRequestDTO
    {
        //    public string SourceAccountId { get; set; }
        //    public string DestinationAccountId { get; set; }
        //    public string DestinationAccountName { get; set; }
        //    public decimal Amount { get; set; }
        //    public string Narration { get; set; }
        //    public string ClientReference { get; set; }
        //    public string DestinationBankCode { get; set; }
        //    public bool IsScheduled { get; set; }
        //    public string PaymentName { get; set; }
        //    public JobFrequency PaymentFrequency { get; set; }
        //    public DayOfWeek DayOfTheWeek { get; set; }
        //    public DateTime? StartDate { get; set; }
        //    public DateTime? EndDate { get; set; }
        //    public int StartMonth { get; set; }
        //    public int EndMonth { get; set; }
        //    public int DayOfTheMonth { get; set; }
        //    public DateTime? OneTimePaymentDate { get; set; }
        //    public bool IsValid(out string problemSource)
        //    {
        //        problemSource = string.Empty;

        //        if (string.IsNullOrEmpty(SourceAccountId))
        //        {
        //            problemSource = "Source account number";
        //            return false;
        //        }
        //        if (string.IsNullOrEmpty(DestinationAccountId))
        //        {
        //            problemSource = "Destination account number";
        //            return false;
        //        }
        //        if (SourceAccountId.Any(c => !char.IsDigit(c)))
        //        {
        //            problemSource = "Source account number must be numeric";
        //            return false;
        //        }
        //        if (DestinationAccountId.Any(c => !char.IsDigit(c)))
        //        {
        //            problemSource = "Destination account number must be numeric";
        //            return false;
        //        }
        //        if (Amount <= 0)
        //        {
        //            problemSource = "Amount";
        //            return false;
        //        }
        //        if (string.IsNullOrEmpty(Narration))
        //        {
        //            problemSource = "Narration";
        //            return false;
        //        }
        //        //if (Narration.Any(c => char.IsPunctuation(c)) || Narration.Any(c => char.IsSymbol(c)))
        //        //{
        //        //    problemSource = "Narration: Special characters not allowed";
        //        //    return false;
        //        //}
        //        if (string.IsNullOrEmpty(ClientReference))
        //        {
        //            problemSource = "Client Reference";
        //            return false;
        //        }
        //        if (string.IsNullOrEmpty(DestinationBankCode))
        //        {
        //            problemSource = "Destination Bank Code";
        //            return false;
        //        }
        //        if (string.Equals(DestinationAccountId, SourceAccountId))
        //        {
        //            problemSource = "destination";
        //            return false;
        //        }
        //        if (IsScheduled) 
        //        {
        //            if (!Enum.IsDefined(typeof(JobFrequency), PaymentFrequency))
        //            {
        //                problemSource = "Payment frequency out of range";
        //                return false;
        //            }
        //            if (string.IsNullOrEmpty(PaymentName))
        //            {
        //                problemSource = "Payment Name";
        //                return false;
        //            }
        //            if (PaymentFrequency.Equals(JobFrequency.OneOf))
        //            {
        //                if (OneTimePaymentDate == null || OneTimePaymentDate.Value <= DateTime.Now.Date)
        //                {
        //                    problemSource = "One Time Payment Date";
        //                    return false;
        //                }
        //            }
        //            if (PaymentFrequency.Equals(JobFrequency.Weekly))
        //            {
        //                if (StartDate.Value < DateTime.Now.Date)
        //                {
        //                    problemSource = "Past start date supplied";
        //                    return false;
        //                }
        //                if (EndDate.Value < StartDate.Value.AddDays(7))
        //                {
        //                    problemSource = "End date not up to a week from start date";
        //                    return false;
        //                }
        //                if (!Enum.IsDefined(typeof(DayOfWeek), DayOfTheWeek))
        //                {
        //                    problemSource = "Day of the week out of range";
        //                    return false;
        //                }
        //            }
        //            if (PaymentFrequency.Equals(JobFrequency.Monthly))
        //            {
        //                if (!Enum.IsDefined(typeof(MonthOfYear), StartMonth) || !Enum.IsDefined(typeof(MonthOfYear), EndMonth))
        //                {
        //                    problemSource = "Start or End Month out of range";
        //                    return false;
        //                }
        //                if (StartMonth < DateTime.Now.Date.Month)
        //                {
        //                    problemSource = "Past start month supplied";
        //                    return false;
        //                }
        //                if (EndMonth <= StartMonth)
        //                {
        //                    problemSource = "End month must be greater than start month";
        //                    return false;
        //                }
        //                if (DayOfTheMonth < 1 || DayOfTheMonth >30)
        //                {
        //                    problemSource = "Day of month out of range";
        //                    return false;
        //                }
        //            }
        //        }
        //        return true;
        //    }
        //}

        //public enum PaymentFrequency
        //{
        //    once = 1, weekly, monthly
        //}


        //public enum MonthOfYear
        //{
        //    January = 1, February, March, April, May, June, July, August, September, October, November, December
    }
}
