using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.StatementProcessor;
using ProjectY.Middleware.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Core.StatementProcessor
{
    public class StatementProcessor : IStatementProcessor
    {
        private readonly HttpClient _client;
        private readonly ILogger<StatementProcessor> _logger;
        private readonly SystemSettings _settings;
        private readonly StatementServiceSettings _statementSettings;
        private const string DATE_FORMAT = "yyyy-MM-dd";
        internal const string _prefix = "ST";
        private const int PDF_FORMAT = 1; //PDF
        public StatementProcessor(IOptions<StatementServiceSettings> statementSettingsProvider,
            IHttpClientFactory factory, ILogger<StatementProcessor> logger, IOptions<SystemSettings> settings)
        {
            _client = factory.CreateClient("HttpMessageHandler");
            _logger = logger;
            _settings = settings.Value;
            _statementSettings = statementSettingsProvider.Value;

            BuildStatementClient();
        }

        private void BuildStatementClient()
        {
            _client.BaseAddress = new Uri(_statementSettings.BaseAddress);
            _client.DefaultRequestHeaders.Add("AppId", _statementSettings.AppId);
            _client.DefaultRequestHeaders.Add("AppKey", _statementSettings.AppKey);
        }
        public async Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(string accountNumber, DateTime start, DateTime end)
        {
            var request = new GetStatementRequest(_settings.CountryId)
            {
                AccountNumber = accountNumber,
                StartDate = start.ToString(DATE_FORMAT),
                EndDate = end.ToString(DATE_FORMAT),
                RequestId = GenerateReference()
            };
            var response = new PayloadResponse<IEnumerable<StatementRecordDTO>>(false);
            var serviceResponse = await PostMessage<StatementResponse, GetStatementRequest>(request, _statementSettings.GetStatementPath, _client);

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            var result = new List<StatementRecordDTO>(serviceResponse.Transactions.Count);

            foreach (var item in serviceResponse.Transactions.OrderByDescending(x => x.Ordinal))
            {
                var extraNarration = string.IsNullOrEmpty(item.AdditonalNarration) ? string.Empty : item.AdditonalNarration;
                result.Add(new StatementRecordDTO
                {
                    Amount = item.Amount,
                    Description = $"{item.Narration}{extraNarration}",
                    Date = DateTime.Parse(item.PostedDate),
                    IsCredit = item.DrCr == "C",
                    PostedDate = item.PostedDate,
                    TranId = item.TranId
                });

            }
            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }

        private async Task<T> PostMessage<T, U>(U request, string path, HttpClient client)
        {
            var input = Util.SerializeAsJson(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/json");
            var rawResponse = await client.PostAsync(path, message);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"Statement Processor Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure"); //TODO: Replace with gateway error
            }
            return Util.DeserializeFromJson<T>(body);
        }

        private static string GenerateReference()
        {
            return Guid.NewGuid().ToString();
        }

        public async Task<BasicResponse> SendStatement(string accountNumber, string emailAddress, DateTime start, DateTime end)
        {
            var request = new SendStatementRequest(_settings.CountryId)
            {
                AccountNumber = accountNumber,
                StartDate = start.ToString(DATE_FORMAT),
                EndDate = end.ToString(DATE_FORMAT),
                RequestId = GenerateReference(),
                Email = emailAddress,
                Requester = accountNumber,
                FormatTypeId = PDF_FORMAT
            };
            var response = new BasicResponse(false);
            var serviceResponse = await PostMessage<BaseResponse, SendStatementRequest>(request, _statementSettings.SendStatementPath, _client);

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<TransactionDetailsDTO>> GetTransactionDetails(string tranId, string tranDate, string accountNnumber)
        {
            var request = new TransactionDetailsRequest(_settings.CountryId)
            {
                TranId = tranId,
                TranDate = tranDate,
                AccountNumber = accountNnumber
            };
            var response = new PayloadResponse<TransactionDetailsDTO>(false);

            var serviceResponse = await PostMessage<TransactionDetailsResponse, TransactionDetailsRequest>(request, _statementSettings.TranDetailsPath, _client);

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var sourceDetails = serviceResponse.TransactionDetails.FirstOrDefault(x => x.PartTranType == "D");
            var beneficiaryDetails = serviceResponse.TransactionDetails.FirstOrDefault(x => x.PartTranType == "C");

            var payload = new TransactionDetailsDTO()
            {
                TranDate = sourceDetails.TranDate,
                Amount = sourceDetails.TranAmount,
                DestinationAccountName = beneficiaryDetails.AccountName,
                DestinationAcountNumber = beneficiaryDetails.AccountNumber,
                Narration = sourceDetails.TranParticular,
                ReferenceNumber = sourceDetails.ReferenceNumber,
                //SourceAccountNumber = sourceDetails.AccountNumber
            };

            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<PdfStatementResponseDTO>> GetPdfStatement(string accountNumber, DateTime start, DateTime end)
        {
            var request = new PdfStatementRequest(_settings.CountryId)
            {
                AccountNumber = accountNumber,
                StartDate = start.ToString(DATE_FORMAT),
                EndDate = end.ToString(DATE_FORMAT),
                RequestId = GenerateReference(),
                Requester = accountNumber,
                FormatTypeId = PDF_FORMAT
            };
            var response = new PayloadResponse<PdfStatementResponseDTO>(false);

            var serviceResponse = await PostMessage<PdfStatementResponse, PdfStatementRequest>(request, _statementSettings.PdfStatement, _client);

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }


            var payload = new PdfStatementResponseDTO()
            {
                Base64Statement = serviceResponse.Base64EncodedStatement
            };

            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }
    }
}
