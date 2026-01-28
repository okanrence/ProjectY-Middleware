using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.FIP
{
    public class FipServiceProvider : IFipProcessor
    {
        private readonly FipServiceSettings _fipSettings;
        private readonly ChannelFactory<IService> _factory;
        private readonly IService _serviceProxy;
        private readonly ILogger<FipServiceProvider> _logger;
        private const int FIP_SUCCESS_CODE = 2;

        public FipServiceProvider(IOptions<FipServiceSettings> fipSettings, ILogger<FipServiceProvider> logger)
        {
            _fipSettings = fipSettings.Value;
            _factory = new ChannelFactory<IService>(new BasicHttpsBinding(BasicHttpsSecurityMode.Transport), new EndpointAddress(_fipSettings.Url));
            _factory.Credentials.ServiceCertificate.SslCertificateAuthentication =
               new X509ServiceCertificateAuthentication()
               {
                   CertificateValidationMode = X509CertificateValidationMode.None,
                   RevocationMode = System.Security.Cryptography.X509Certificates.X509RevocationMode.NoCheck
               };
            _serviceProxy = _factory.CreateChannel();
            _logger = logger;

        }

        public async Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiryAsync(string accountNumber, string bankCode)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(false);
            var header = new HeaderRequest();
            var request = new SNEPARAM();
            header.AliasID = new Random().Next(0, 100000000).ToString();
            header.RelationshipName = header.AliasID;
            header.TraceID = _fipSettings.TraceID + new Random().Next(0, 100000000);

            request.AcctNumber = accountNumber;
            request.Channel = _fipSettings.ChannelID;
            request.DestBankCode = _fipSettings.UseTestBankCodes ? $"999{bankCode}" : bankCode;
            request.Header = header;

            _logger.LogInformation($"Initiating FIP name lookup. Request => {Util.SerializeAsJson(request)}");

            var fipResponse = await _serviceProxy.SingleNameEnquiryAsync(request);
            _logger.LogInformation($"FIP name lookup. Response => {Util.SerializeAsJson(fipResponse)}");

            if (fipResponse.RespCode != FIP_SUCCESS_CODE)
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = fipResponse.RespCode.ToString(), Description = fipResponse.Response
                };

                return response;
            }
            response.IsSuccessful = true;
            response.SetPayload(new NameEnquiryResponseDTO { Name = fipResponse.AcctName });
            return response;
        }

        public async Task<PayloadResponse<string>> TransferAsync(ExternalTransferDTO request)
        {
            var response = new PayloadResponse<string>(false);

            var header = new HeaderRequest();
            var fipRequest = new SDCPARAM();

            header.AliasID = request.SourceAccountCif;
            header.RelationshipName = request.SourceAccountCif;
            header.TraceID = request.Reference;

            fipRequest.AuditId = Convert.ToInt64(request.Reference);
            fipRequest.Channel = _fipSettings.ChannelID;
            fipRequest.CreditAcctName = request.BeneficiaryName;
            fipRequest.CreditAcctNumber = request.BeneficiaryAccountNumber;
            fipRequest.DebitAcctName = request.SourceAccountName;
            fipRequest.DebitAcctNumber = request.SourceAccountNumber;
            fipRequest.DestBankCode = _fipSettings.UseTestBankCodes ? $"999{request.BeneficiaryBankCode}" : request.BeneficiaryBankCode;
            fipRequest.Header = header;
            fipRequest.Narration = request.Narration;
            fipRequest.SolId = request.SourceAccountSolId;
            fipRequest.Value = Convert.ToDouble(request.Amount);
            _logger.LogInformation($"Initiating FIP SingleDirectCredit. Request => {Util.SerializeAsJson(request)}");

            var nipResponse = await _serviceProxy.SingleDirectCreditAsync(fipRequest);
            _logger.LogInformation($"FIP SingleDirectCredit. Response => {Util.SerializeAsJson(nipResponse)}");

            if (nipResponse.RespCode != FIP_SUCCESS_CODE)
            {

                response.Error = new ErrorResponse
                {
                    ErrorCode = nipResponse.RespCode.ToString()
                };

                return response;
            }
            response.IsSuccessful = true;
            response.SetPayload(nipResponse.Session);
            return response;
        }

        public async Task<IEnumerable<OtherBankDTO>> GetBanksAsync()
        {
            var response = new PayloadResponse<IEnumerable<OtherBankDTO>>(false);
            var random = new Random().Next(0, 100000000).ToString();
            var header = new HeaderRequest
            {
                AliasID = random,
                RelationshipName = random,
                TraceID = _fipSettings.TraceID + new Random().Next(0, 100000000)
            };

            _logger.LogInformation("Initiating FIP Get bank list");

            var fipResponse = await _serviceProxy.AvailableBanksAsync();

            if (fipResponse.Length < 1)
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = ResponseCodes.GENERAL_ERROR
                };
            }

            return fipResponse.Select(x => new OtherBankDTO() { BankCode = x.Code, BankName = x.Name }).ToList();

        }

        public async Task<PayloadResponse<double>> GetApplicableChargesAsync(double amount)
        {
            var response = new PayloadResponse<double>(false);
            _logger.LogInformation($"Initiating FIP Get applicable charge for amount => {amount}");
            var charge = await _serviceProxy.ApplicableChargeAsync(amount);
            _logger.LogInformation($"Get applicable charge. Response => {charge}");
            response.IsSuccessful = true;
            response.SetPayload(charge);
            return response;
        }
    }
}
