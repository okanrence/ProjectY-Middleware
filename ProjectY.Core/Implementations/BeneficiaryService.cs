using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BeneficiaryService : CommonServices, IBeneficiaryService
    {
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly IMessageProvider _messageProvider;

        public BeneficiaryService(IBeneficiaryDAO beneficiaryDAO, IMessageProvider messageProvider, ISecretQuestionDAO secretQuestionDAO,
                                  ICryptoProvider cryptoProvider, ILogger<BeneficiaryService> logger) :
                                  base(secretQuestionDAO, messageProvider, logger, cryptoProvider)
        {
            _beneficiaryDAO = beneficiaryDAO;
            _messageProvider = messageProvider;
        }

        public async Task<BasicResponse> AddBeneficiaryAsync(AddBeneficiaryRequestDTO request, long userId)
        {
            var response = new BasicResponse(false);
            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }

            var beneficiary = new Beneficiary
            {
                UserId = userId,
                AccountId = request.AccountId,
                AccountName = request.AccountName,
                BankCode = request.BankCode,
                BillerId = request.BillerId,
                BillerName = request.BillerName,
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                IsActive = true,
                Reference = Guid.NewGuid().ToString(),
                BeneficiaryType = request.BeneficiaryType
            };

            await _beneficiaryDAO.Add(beneficiary);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> DeactivateAsync(string reference)
        {
            var response = new BasicResponse(false);
            if (string.IsNullOrEmpty(reference))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        _messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER));
            };

            var beneficiary = await _beneficiaryDAO.FindByReference(reference);
            if (beneficiary == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            beneficiary.IsActive = false;
            beneficiary.DateUpdated = DateTime.Now;

            await _beneficiaryDAO.Deactivate(beneficiary);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BeneficiariesDTO>>> GetBeneficiariesAsync(long userId)
        {
            var response = new PayloadResponse<IEnumerable<BeneficiariesDTO>>(false);
            var beneficiaries = await _beneficiaryDAO.FindByUserId(userId);

            if (beneficiaries.Count() <= 0)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BeneficiariesDTO>>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            var payload = beneficiaries.Select(x => new BeneficiariesDTO() { AccountId = x.AccountId, BeneficiaryType = x.BeneficiaryType, BankCode = x.BankCode, AccountName = x.AccountName, BillerId = x.BillerId, BillerName = x.BillerName, ProductCode = x.ProductCode, ProductName = x.ProductName, Reference = x.Reference });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }
    }
}
