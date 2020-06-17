using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class ComplaintManagementService : IComplaintManagementService
    {
        private readonly IComplaintManagementProvider _cmProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IComplaintDAO _complaint;
        public ComplaintManagementService(IComplaintManagementProvider cmProvider, IMessageProvider messageProvider, IComplaintDAO complaint)
        {
            _cmProvider = cmProvider;
            _messageProvider = messageProvider;
            _complaint = complaint;
        }

        public async Task<PayloadResponse<CreateComplaintResponseDTO>> CreateComplaint(CreateComplaintRequestDTO request)
        {

            var response = new PayloadResponse<CreateComplaintResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<CreateComplaintResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var complaint = new Complaint
            {
                AccountNumber = request.AccountNumber,
                BankUsed = request.BankUsed,
                CardVariant = request.CardVariant,
                CategoryName = request.CategoryName,
                Channel = request.Channel,
                ChannelName = request.ChannelName,
                ComplaintOrigin = request.ComplaintOrigin,
                ComplaintType = request.ComplaintType,
                CountryId = request.CountryId,
                Currency = request.Currency,
                CustomerCIF = request.CustomerCIF,
                CustomerName = request.CustomerName,
                Description = request.Description,
                EChannelMedium = request.EChannelMedium,
                Email = request.Email,
                FirstBankBranchCode = request.FirstBankBranchCode,
                FirstBankBranchName = request.FirstBankBranchName,
                FirstMobileNumber = request.FirstMobileNumber,
                HasFinancialImplication = request.HasFinancialImplication,
                Pan = request.Pan,
                MobileNumber = request.MobileNumber,
                OtherBankName = request.OtherBankName,
                PayCategory = request.PayCategory,
                PetitionersPrayer = request.PetitionersPrayer,
                PhoneNumber = request.PhoneNumber,
                PreferredCommChannel = request.PreferredCommChannel,
                Priority = request.Priority,
                ReceiversAccountNumber = request.ReceiversAccountNumber,
                ReceiversName = request.ReceiversName,
                RecipientBank = request.RecipientBank,
                ReferenceID = request.ReferenceID,
                RequestedClosureDate = request.RequestedClosureDate,
                RequestedService = request.RequestedService,
                SmartCardNumber = request.SmartCardNumber,
                SourceChannel = request.SourceChannel,
                SourceEmail = request.SourceEmail,
                SourceMobile = request.SourceMobile,
                Title = request.Title,
                MultipleTransactions = request.MultipleTransactions,
                TransactionAmount = request.TransactionAmount,
                TransactionAmount1 = request.TransactionAmount1,
                TransactionAmount2 = request.TransactionAmount2,
                TransactionAmount3 = request.TransactionAmount3,
                TransactionDate = request.TransactionDate,
                Type = request.Type,
                IsActive = ComplaintIsActive.Started.ToString(),
                DateCreated = DateTime.Now
            };

            complaint.Id = await _complaint.Add(complaint);

            var createComplaint = new CreateComplaintRequestDTO
            {
                AccountNumber = request.AccountNumber,
                BankUsed = request.BankUsed,
                CardVariant = request.CardVariant,
                CategoryName = request.CategoryName,
                Channel = request.Channel,
                ChannelName = request.ChannelName,
                ComplaintOrigin = request.ComplaintOrigin,
                ComplaintType = request.ComplaintType,
                CountryId = request.CountryId,
                Currency = request.Currency,
                CustomerCIF = request.CustomerCIF,
                CustomerName = request.CustomerName,
                Description = request.Description,
                EChannelMedium = request.EChannelMedium,
                Email = request.Email,
                FirstBankBranchCode = request.FirstBankBranchCode,
                FirstBankBranchName = request.FirstBankBranchName,
                FirstMobileNumber = request.FirstMobileNumber,
                HasFinancialImplication = request.HasFinancialImplication,
                Pan = request.Pan,
                MobileNumber = request.MobileNumber,
                OtherBankName = request.OtherBankName,
                PayCategory = request.PayCategory,
                PetitionersPrayer = request.PetitionersPrayer,
                PhoneNumber = request.PhoneNumber,
                PreferredCommChannel = request.PreferredCommChannel,
                Priority = request.Priority,
                ReceiversAccountNumber = request.ReceiversAccountNumber,
                ReceiversName = request.ReceiversName,
                RecipientBank = request.RecipientBank,
                ReferenceID = request.ReferenceID,
                RequestedClosureDate = request.RequestedClosureDate,
                RequestedService = request.RequestedService,
                SmartCardNumber = request.SmartCardNumber,
                SourceChannel = request.SourceChannel,
                SourceEmail = request.SourceEmail,
                SourceMobile = request.SourceMobile,
                Title = request.Title,
                MultipleTransactions = request.MultipleTransactions,
                TransactionAmount = request.TransactionAmount,
                TransactionAmount1 = request.TransactionAmount1,
                TransactionAmount2 = request.TransactionAmount2,
                TransactionAmount3 = request.TransactionAmount3,
                TransactionDate = request.TransactionDate,
                Type = request.Type
            };

            var serviceResponse = await _cmProvider.CreateComplaint(createComplaint);
            if (!serviceResponse.IsSuccessful)
            {
                complaint.IsActive = ComplaintIsActive.CreationFailed.ToString();
                await _complaint.Update(complaint);

                return ErrorResponse.Create<PayloadResponse<CreateComplaintResponseDTO>>(
                        FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                        "Error creating Complaint");
            }

            var createdComplaint = serviceResponse.GetPayload();
            complaint.IsActive = ComplaintIsActive.Created.ToString();
            complaint.StatusDescription = createdComplaint.StatusDescription;
            complaint.TrackingNumber = createdComplaint.TrackingNumber;
            await _complaint.Update(complaint);

            var createComplaintResponse = new CreateComplaintResponseDTO
            {
                TrackingNumber = createdComplaint.TrackingNumber
            };

            response.IsSuccessful = true;
            response.SetPayload(createComplaintResponse);
            return response;
        }

        public async Task<PayloadResponse<ComplaintStatusResponseDTO>> GetComplaintStatus(ComplaintStatusRequestDTO request)
        {

            var response = new PayloadResponse<ComplaintStatusResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<ComplaintStatusResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };
            var serviceResponse = await _cmProvider.GetComplaintStatus(request.TrackingNumber);
            if (!serviceResponse.IsSuccessful)
            {
                return serviceResponse;
            }
            var result = new ComplaintStatusResponseDTO
            {
                Status = serviceResponse.GetPayload().Status,
                StatusReason = serviceResponse.GetPayload().StatusReason
            };

            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }
    }
}
