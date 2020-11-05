using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AddBeneficiaryRequestDTO
    {
        public string AccountId { get; set; }
        public string AccountName { get; set; }
        public string BankCode { get; set; }
        public string BillerId { get; set; }
        public string BillerName { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public BeneficiaryType BeneficiaryType { get; set; }
        public string Pin { get; set; }
      //  public AnswerDTO Answer { get; set; }
        public bool IsValid(out string sourceModel)
        {

            sourceModel = string.Empty;

            if (!(Enum.IsDefined(typeof(BeneficiaryType), BeneficiaryType)))
            {
                sourceModel = "Beneficiary type supplied is not defiend";
                return false;
            }
            if (string.IsNullOrEmpty(AccountId))
            {
                sourceModel = "Account Id";
                return false;
            }
            if (BeneficiaryType.Equals(BeneficiaryType.Transfers))
            {
                if (string.IsNullOrEmpty(AccountName))
                {
                    sourceModel = "Account Name";
                    return false;
                }
                if (string.IsNullOrEmpty(BankCode))
                {
                    sourceModel = "Bank Code";
                    return false;
                }
            }
            if (BeneficiaryType.Equals(BeneficiaryType.BillPayments))
            {
                if (string.IsNullOrEmpty(BillerId))
                {
                    sourceModel = "Biller Id";
                    return false;
                }
                if (string.IsNullOrEmpty(BillerName))
                {
                    sourceModel = "Biller Name";
                    return false;
                }
                if (string.IsNullOrEmpty(ProductCode))
                {
                    sourceModel = "Product Code";
                    return false;
                }
                if (string.IsNullOrEmpty(ProductName))
                {
                    sourceModel = "Product Name";
                    return false;
                }
                if (string.IsNullOrEmpty(Pin))
                {
                    sourceModel = "Pin";
                    return false;
                }
            }
            //if (!Answer.IsValid(out sourceModel))
            //{
            //    return false;
            //}

            return true;
        }
    }
}

