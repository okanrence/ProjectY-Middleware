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
            _factory = new ChannelFactory<IService>(new BasicHttpBinding(BasicHttpSecurityMode.None), new EndpointAddress(_fipSettings.Url));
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
            request.DestBankCode = bankCode;
            request.Header = header;

            _logger.LogInformation("Initiating FIP name lookup. Bank = {0}, account = {1}", bankCode, accountNumber);

            var fipResponse = await _serviceProxy.SingleNameEnquiryAsync(request);

            _logger.LogInformation("FIP name lookup response. Bank = {0}, account = {1}. Code = {2}",
                                bankCode, accountNumber, fipResponse.RespCode);

            if (fipResponse.RespCode != FIP_SUCCESS_CODE)
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = fipResponse.RespCode.ToString()
                };
            }
            response.IsSuccessful = true;
            response.SetPayload(new NameEnquiryResponseDTO { Name = fipResponse.AcctName });
            return response;
        }

        public async Task<BasicResponse> TransferAsync(ExternalTransferDTO request)
        {
            var response = new BasicResponse(false);

            var charges = new CustomAccountCharges();

            var header = new HeaderRequest();
            var fipRequest = new SDCPARAMCUSTOMACCOUNTCHARGES();

            header.AliasID = request.SourceAccountCif;
            header.RelationshipName = request.SourceAccountCif;
            header.TraceID = request.Reference;

            charges.BANK_COMM = new KeyValuePair<string, decimal>(_fipSettings.IncomeAccountNumber, _fipSettings.NIBSSCommission);
            charges.NIP_COMM = _fipSettings.NIBSSCommission;
            charges.VAT = _fipSettings.NIBSSVAT;
            charges.NIP_VAT = _fipSettings.NIBSSVAT;

            fipRequest.AuditId = Convert.ToInt64(request.Reference);
            fipRequest.Channel = _fipSettings.ChannelID;
            fipRequest.CreditAcctName = request.BeneficiaryName;
            fipRequest.CreditAcctNumber = request.BeneficiaryAccountNumber;
            fipRequest.customAccountCharges = charges;
            fipRequest.DebitAcctName = request.SourceAccountName;
            fipRequest.DebitAcctNumber = request.SourceAccountNumber;
            fipRequest.DestBankCode = request.BeneficiaryBankCode;
            fipRequest.Header = header;
            fipRequest.Narration = request.Narration;
            fipRequest.SolId = request.SourceAccountSolId;
            fipRequest.Value = Convert.ToDouble(request.Amount);

            var nipResponse = await _serviceProxy.SingleDirectCreditCustomAccountChargesAsync(fipRequest);

            if (nipResponse.RespCode != FIP_SUCCESS_CODE)
            {

                response.Error = new ErrorResponse
                {
                    ErrorCode = nipResponse.RespCode.ToString()
                };
            }
            response.IsSuccessful = true;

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
    }
}
