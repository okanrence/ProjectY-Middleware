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
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BeneficiaryService : CommonServices, IBeneficiaryService
    {
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<BeneficiaryService> _logger;
        private readonly IUserDAO _userDAO;
        private readonly ICryptoProvider _cryptoProvider;

        public BeneficiaryService(IBeneficiaryDAO beneficiaryDAO, IMessageProvider messageProvider, ISecretQuestionDAO secretQuestionDAO,
                                  ICryptoProvider cryptoProvider, ILogger<BeneficiaryService> logger, IUserDAO userDAO) :
                                  base(secretQuestionDAO, messageProvider, logger, cryptoProvider)
        {
            _beneficiaryDAO = beneficiaryDAO;
            _messageProvider = messageProvider;
            _logger = logger;
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
        }

        public async Task<BasicResponse> AddBeneficiaryAsync(AddBeneficiaryRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var user = await _userDAO.Find(userId);

            var response = new BasicResponse(false);
            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validatePin = await ValidatePin(request.Pin, user.Pin, user.PinSalt);

            if (!validatePin.IsSuccessful)
            {
                response.FaultType = validatePin.FaultType;
                response.Error = validatePin.Error;
                return response;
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
            _logger.LogInformation($"{nameof(reference)} => {Util.SerializeAsJson(reference)}");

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
            _logger.LogInformation($"{nameof(userId)} => {Util.SerializeAsJson(userId)}");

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
