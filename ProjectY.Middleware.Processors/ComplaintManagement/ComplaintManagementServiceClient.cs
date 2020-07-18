using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class ComplaintManagementServiceClient : IComplaintsProcessor
    {
        private readonly HttpClient _client;
        private readonly ComplaintManagementServiceSettings _cmSettings;
        private readonly ILogger _logger;
        internal const string _prefix = "CM";

        public ComplaintManagementServiceClient(IOptions<ComplaintManagementServiceSettings> cmSettings, IHttpClientFactory factory, 
                                                ILogger<ComplaintManagementServiceClient> logger)
        {
            _cmSettings = cmSettings.Value;
            _client = factory.CreateClient("HttpMessageHandler");
            BuildCMClient();
            _logger = logger;
        }

        private void BuildCMClient()
        {
            _client.BaseAddress = new Uri(_cmSettings.BaseAddress);
            _client.DefaultRequestHeaders.Add("Token", _cmSettings.Token);
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        protected async Task<T> PostMessage<T, U>(U request, string path) where T:BaseResponse
        {
            var input = Util.SerializeAsJson<U>(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/json");
            var rawResponse = await _client.PostAsync(path, message);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"Complaint Management Response : {body}");

            try
            {
                var result = Util.DeserializeFromJson<T>(body);
            
                return result;
            }
            catch (Exception e)
            {
                _logger.LogInformation($"Error deserializing complaint management response: {e}");
                throw new Exception("Failed to deserialize complaint management response."); 
            }

        }

        public async Task<PayloadResponse<ComplaintStatusResponse>> GetComplaintStatus(string trackingNumber)
        {
            var response = new PayloadResponse<ComplaintStatusResponse>(false);
            var request = new ComplaintStatusRequest
            {
                TrackingNumber = trackingNumber
            };
            var serviceResponse = await PostMessage<ComplaintStatusResponse, ComplaintStatusRequest>(request, _cmSettings.ComplaintStatusEndPoint);
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}-{serviceResponse.ResponseCode}",
                    Description = serviceResponse.ResponseDescription
                };
                return response;
            }

            var result = new ComplaintStatusResponse
            {
                IsSuccess = serviceResponse.IsSuccess,
                Status = serviceResponse.Status,
                StatusReason = serviceResponse.StatusReason
            };

            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }

        public async Task<PayloadResponse<CreateComplaintResponse>> CreateComplaint(CreateComplaintRequest request)
        {

            var response = new PayloadResponse<CreateComplaintResponse>(false);

            var complaintRequest = new CreateComplaintRequest
            {
                AccountNumber = request.AccountNumber,
                BankUsed = request.BankUsed,
                CardVariant = request.CardVariant,
                CategoryName = request.CategoryName,
                Channel = request.Channel,
                ChannelName = request.ChannelName,
                ComplaintOrigin = _cmSettings.ComplaintOrigin,
                ComplaintType = request.ComplaintType,
                CountryId = _cmSettings.CountryId,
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
                SourceChannel = _cmSettings.ComplaintOrigin,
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

            var serviceResponse = await PostMessage<CreateComplaintResponse, CreateComplaintRequest>(complaintRequest, _cmSettings.CreateComplaintEndPoint);
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}-{serviceResponse.ResponseCode}",
                    Description = serviceResponse.ResponseDescription
                };
                return response;
            }

            var result = new CreateComplaintResponse
            {
                Status = serviceResponse.Status,
                StatusDescription = serviceResponse.StatusDescription,
                TrackingNumber = serviceResponse.TrackingNumber
            };

            response.IsSuccessful = true;
            response.SetPayload(result);

            return response;
        }
    }
}
