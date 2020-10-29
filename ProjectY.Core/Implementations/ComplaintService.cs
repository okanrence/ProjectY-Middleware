using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Processors;
using System.Linq;

namespace ProjectY.Middleware.Core.Implementations
{
    public class ComplaintService : IComplaintService
    {
        private readonly IComplaintsProcessor _cmProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<ComplaintService> _logger;
        private readonly IComplaintDAO _complaintDAO;
        private readonly ComplaintManagementServiceSettings _cmSettings;
        private readonly IUserDAO _userDAO;
        public ComplaintService(IComplaintsProcessor cmProvider, IMessageProvider messageProvider, ILogger<ComplaintService> logger,
                                          IComplaintDAO complaintDAO, IOptions<ComplaintManagementServiceSettings> cmSettings,
                                          IUserDAO userDAO)
        {
            _cmProvider = cmProvider;
            _messageProvider = messageProvider;
            _logger = logger;
            _complaintDAO = complaintDAO;
            _cmSettings = cmSettings.Value;
            _userDAO = userDAO;
        }

        public async Task<PayloadResponse<CreateComplaintResponseDTO>> CreateComplaint(CreateComplaintRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<CreateComplaintResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<CreateComplaintResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);
            var customerName = $"{user.FirstName} {user.MiddleName} {user.LastName}";

            var complaint = new Complaint
            {
                UserId = userId,
                AccountNumber = request.AccountNumber,
                BankUsed = request.BankUsed,
                CardVariant = request.CardVariant,
                CategoryName = request.CategoryName.ToString(),
                Channel = request.Channel,
                ChannelName = request.ChannelName,
                ComplaintOrigin = _cmSettings.ComplaintOrigin,
                ComplaintType = ((int)request.ComplaintType).ToString(),
                CountryId = _cmSettings.CountryId,
                Currency = request.Currency,
                CustomerCIF = user.Cif,
                CustomerName = customerName,
                Description = request.Description,
                EChannelMedium = ((int)request.EChannelMedium).ToString(),
                Email = user.EmailAddress,
                FirstBankBranchCode = request.FirstBankBranchCode,
                FirstBankBranchName = request.FirstBankBranchName,
                FirstMobileNumber = request.FirstMobileNumber,
                HasFinancialImplication = request.HasFinancialImplication,
                Pan = request.Pan,
                MobileNumber = user.PhoneNumber,
                OtherBankName = request.OtherBankName,
                PayCategory = request.PayCategory,
                PetitionersPrayer = request.PetitionersPrayer,
                PhoneNumber = user.PhoneNumber,
                PreferredCommChannel = request.PreferredCommChannel,
                Priority = ((int)PriorityEnum.High).ToString(),
                ReceiversAccountNumber = request.ReceiversAccountNumber,
                ReceiversName = request.ReceiversName,
                RecipientBank = request.RecipientBank,
                ReferenceID = request.ReferenceID,
                RequestedClosureDate = request.RequestedClosureDate,
                RequestedService = request.RequestedService.ToString(),
                SmartCardNumber = request.SmartCardNumber,
                SourceChannel = _cmSettings.ComplaintOrigin,
                SourceEmail = request.SourceEmail,
                SourceMobile = request.SourceMobile,
                Title = user.Title,
                MultipleTransactions = request.MultipleTransactions,
                TransactionAmount = request.TransactionAmount,
                TransactionAmount1 = request.TransactionAmount1,
                TransactionAmount2 = request.TransactionAmount2,
                TransactionAmount3 = request.TransactionAmount3,
                TransactionDate = request.TransactionDate,
                Type = request.Type,
                CreationStatus = ComplaintIsActive.Started.ToString(),
            };

            complaint.Id = await _complaintDAO.Add(complaint);

            var createComplaint = new CreateComplaintRequest
            {
                AccountNumber = request.AccountNumber,
                BankUsed = request.BankUsed,
                CardVariant = request.CardVariant,
                CategoryName = request.CategoryName,
                Channel = request.Channel,
                ChannelName = request.ChannelName,
                ComplaintType = request.ComplaintType,
                Currency = request.Currency,
                CustomerCIF = user.Cif,
                CustomerName = customerName,
                Description = request.Description,
                EChannelMedium = request.EChannelMedium,
                Email = user.EmailAddress,
                FirstBankBranchCode = request.FirstBankBranchCode,
                FirstBankBranchName = request.FirstBankBranchName,
                FirstMobileNumber = request.FirstMobileNumber,
                HasFinancialImplication = request.HasFinancialImplication,
                Pan = request.Pan,
                MobileNumber = user.PhoneNumber,
                OtherBankName = request.OtherBankName,
                PayCategory = request.PayCategory,
                PetitionersPrayer = request.PetitionersPrayer,
                PhoneNumber = user.PhoneNumber,
                PreferredCommChannel = request.PreferredCommChannel,
                Priority = ((int)PriorityEnum.High).ToString(),
                ReceiversAccountNumber = request.ReceiversAccountNumber,
                ReceiversName = request.ReceiversName,
                RecipientBank = request.RecipientBank,
                ReferenceID = request.ReferenceID,
                RequestedClosureDate = request.RequestedClosureDate,
                RequestedService = request.RequestedService,
                SmartCardNumber = request.SmartCardNumber,
                SourceChannel = _cmSettings.ComplaintOrigin,
                SourceEmail = request.SourceEmail,
                SourceMobile = request.SourceMobile,
                Title = user.Title,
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
                complaint.CreationStatus = ComplaintIsActive.Failed.ToString();
                await _complaintDAO.Update(complaint);

                return ErrorResponse.Create<PayloadResponse<CreateComplaintResponseDTO>>(
                        FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                        serviceResponse.Error.Description);
            }

            var createdComplaint = serviceResponse.GetPayload();

            complaint.CreationStatus = ComplaintIsActive.Successful.ToString();
            complaint.RealTimeStatus = RealTimeStatusEnum.Active.ToString();
            complaint.RealTimeStatusReason = "In Progress";
            complaint.StatusDescription = createdComplaint.StatusDescription;
            complaint.TrackingNumber = createdComplaint.TrackingNumber;
            await _complaintDAO.Update(complaint);

            var createComplaintResponse = new CreateComplaintResponseDTO
            {
                StatusReason = complaint.RealTimeStatusReason,
                TrackingNumber = createdComplaint.TrackingNumber
            };

            response.IsSuccessful = true;
            response.SetPayload(createComplaintResponse);
            return response;
        }

        public async Task<PayloadResponse<ComplaintStatusResponseDTO>> GetComplaintStatus(ComplaintStatusRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<ComplaintStatusResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<ComplaintStatusResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };



            var localComplaint = await _complaintDAO.Find(request.TrackingNumber);
            if (localComplaint == null)
            {
                return ErrorResponse.Create<PayloadResponse<ComplaintStatusResponseDTO>>(
                       FaultMode.INVALID_OBJECT_STATE, ResponseCodes.COMPLAINT_NOT_FOUND,
                       _messageProvider.GetMessage(ResponseCodes.COMPLAINT_NOT_FOUND));
            }

            ComplaintStatusResponseDTO complaintResult = new ComplaintStatusResponseDTO();

            if (localComplaint.RealTimeStatus == RealTimeStatusEnum.Resolved.ToString())
            {
                complaintResult.StatusReason = localComplaint.RealTimeStatusReason;
            }
            else
            {
                var serviceResponse = await _cmProvider.GetComplaintStatus(request.TrackingNumber);
                if (!serviceResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<PayloadResponse<ComplaintStatusResponseDTO>>(
                            FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                            serviceResponse.Error.Description);
                }

                var serviceResponseValue = serviceResponse.GetPayload();

                localComplaint.RealTimeStatus = serviceResponseValue.Status;
                localComplaint.RealTimeStatusReason = serviceResponseValue.StatusReason;

                await _complaintDAO.Update(localComplaint);

                complaintResult.StatusReason = serviceResponseValue.StatusReason;
            }

            response.IsSuccessful = true;
            response.SetPayload(complaintResult);

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<ComplaintDTO>>> GetAllComplaintsAsync(long userId)
        {
            var response = new PayloadResponse<IEnumerable<ComplaintDTO>>(false);

            var user = await _userDAO.Find(userId);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<ComplaintDTO>>>(
                         FaultMode.INVALID_OBJECT_STATE,
                         ResponseCodes.USER_NOT_FOUND,
                         _messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND));
            }

            var complaints = await _complaintDAO.FindByUserId(userId);
            var payload = complaints.Select(e => new ComplaintDTO
            {
                TrackingNumber = e.TrackingNumber,
                ComplaintType = e.ComplaintType,
                Category = e.CategoryName,
                Description = e.Description,
                Status = e.RealTimeStatus,
                TransactionAmount = e.TransactionAmount
            });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<ComplaintDTO>>> GetComplaintsRangeAsync(DateRangeDTO request, long userId)
        {
            var response = new PayloadResponse<IEnumerable<ComplaintDTO>>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<ComplaintDTO>>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - {sourceModel}");

            }

            var user = await _userDAO.Find(userId);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<ComplaintDTO>>>(
                         FaultMode.INVALID_OBJECT_STATE,
                         ResponseCodes.USER_NOT_FOUND,
                         _messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND));
            }

            var complaints = await _complaintDAO.FindByDateRange(request, userId);
            var payload = complaints.Select(e => new ComplaintDTO
            {
                TrackingNumber = e.TrackingNumber,
                ComplaintType = e.ComplaintType,
                Category = e.CategoryName,
                Description = e.Description,
                Status = e.RealTimeStatus,
                TransactionAmount= e.TransactionAmount
            });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }
    }
}
