using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Bankground.Fakes
{
    public class FakeBillsPaymentProcessor : IBillPaymentsProcessor
    {
        public Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategories()
        {
            var result = new PayloadResponse<IEnumerable<CategoryDTO>>(true);
            var payload = new List<CategoryDTO>()
            {
                new CategoryDTO(){ Description = "Airtime", Id="1", Name="Airtime"},
                new CategoryDTO(){ Description = "Data", Id="2", Name="Data"},
                new CategoryDTO(){ Description = "Internet Services", Id="3", Name="Internet Services"},
                new CategoryDTO(){ Description = "Cable TV", Id="4", Name="Cable TV"}
            };

            result.SetPayload(payload);
            return Task.FromResult(result);
        }

        public Task<PayloadResponse<string>> GetBillerRevision()
        {
            var result = new PayloadResponse<string>(true);
            var payload = "a42f550d9uu7";
            result.SetPayload(payload);
            return Task.FromResult(result);
        }

        public Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillers(string categoryId)
        {
            var result = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(true);
            var payload = new List<BillerCategoryDTO>()
            {

                new BillerCategoryDTO(){ Id ="1", Billers = new List<BillerDTO>(){
                    new BillerDTO() { Id = "1", Name = "Airtel", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "Airtel" },
                    new BillerDTO() { Id = "2", Name = "GLO", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "MTN" },
                    new BillerDTO() { Id = "3", Name = "9mobile", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "9mobile" },
                }.ToArray() },

                 new BillerCategoryDTO(){ Id ="2", Billers = new List<BillerDTO>(){
                     new BillerDTO { Id = "4", Name = "DSTV", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "DSTV" },
                }.ToArray() },

                   new BillerCategoryDTO(){ Id ="3", Billers = new List<BillerDTO>(){
                     new BillerDTO { Id = "5", Name = "Spectranet", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "Spectranet" },
                }.ToArray() }
            };


            //var result = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(true);
            //var payload = new List<BillerCategoryDTO>()
            //{

            //    new BillerCategoryDTO(){ Category= new List< Id ="1", Biller = new List<BillerDTO>(){
            //        new BillerDTO() { Id = "1", Name = "Airtel", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "Airtel" },
            //        new BillerDTO() { Id = "2", Name = "GLO", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "MTN" },
            //        new BillerDTO() { Id = "3", Name = "9mobile", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "9mobile" },
            //    }.ToArray() },

            //     new BillersDTO(){ Id ="1", Biller = new List<BillerDTO>(){
            //        new BillerDTO() { Id = "4", Name = "DSTV", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "DSTV" },
            //    }.ToArray() },

            //      new BillersDTO(){ Id ="1", Biller = new List<BillerDTO>(){
            //        new BillerDTO() { Id = "5", Name = "Spectranet", CurrencyCode = 32, CurrencySymbol = "N", ShortName = "Spectranet" },
            //    }.ToArray() }
            //};



            result.SetPayload(payload);
            return Task.FromResult(result);
        }

        public Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetPaymentItems(string billerId)
        {
            var result = new PayloadResponse<IEnumerable<BillerProductDTO>>(true);
            var payload = new List<BillerProductDTO>()
            {
                new BillerProductDTO(){   Amount = 100, Id="4646", Name="MTN(100)", CurrencyCode=32, CurrencySymbol="N",  AmountType=1, BillerCategoryId="1", BillerId="1", BillerName="MTN", BillerType=1, Code="T664", IsAmountFixed = true, ProductCode="4YTW50"},

                new BillerProductDTO(){   Amount = 200, Id="4649", Name="MTN(200)", CurrencyCode=32, CurrencySymbol="N",  AmountType=1, BillerCategoryId="1", BillerId="1", BillerName="MTN", BillerType=1, Code="T664", IsAmountFixed = true, ProductCode="4YTW59"},

                new BillerProductDTO(){   Amount = 22000, Id="46432", Name="DSTV Premuim", CurrencyCode=32, CurrencySymbol="N",  AmountType=1, BillerCategoryId="4", BillerId="5", BillerName="DSTV", BillerType=1, Code="T664", IsAmountFixed = true, ProductCode="4Y6650"},
            };

            result.SetPayload(payload);
            return Task.FromResult(result);
        }

        public Task<PayloadResponse<BillPaymentResponseDTO>> SendPaymentAdvice(BillPaymentRequestDTO request)
        {
            var result = new PayloadResponse<BillPaymentResponseDTO>(true);
            var payload = new BillPaymentResponseDTO() { Status = 0, TransactionRef = "BillPayment", StatusMessage = "Customer debit was successful, biller notification in progress", PaymentMethodReference = "87689267837838", PaymentReference = "794874094847" };
            result.SetPayload(payload);
            return Task.FromResult(result);
        }

        public Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomer(string customerId)
        {
            var result = new PayloadResponse<CustomerValidationDTO>(true);
            var payload = new CustomerValidationDTO()
            {
                Address = "Lagos, Nigeria",
                Amount = 2000,
                ProductCode = "4Y6650",
                IsAmountFixed = true,
                AmountType = 1,
                AmountTypeDescription = "",
                BasketId = 1,
                CustomerId = "9087722",
                CustomerName = "Olanrewaju Okanrende",
                FullName = "Olanrewaju Okanrende"
            };
            result.SetPayload(payload);
            return Task.FromResult(result);
        }
    }
}
