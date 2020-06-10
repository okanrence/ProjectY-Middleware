using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly ITransferService _transferService;
        private readonly IMessageProvider _messageProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserDAO _userDAO;

        public BeneficiaryService(IBeneficiaryDAO beneficiaryDAO, ITransferService transferService, IMessageProvider messageProvider,
                                  ICryptoProvider cryptoProvider, IUserDAO userDAO)
        {
            _beneficiaryDAO = beneficiaryDAO;
            _transferService = transferService;
            _messageProvider = messageProvider;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
        }

        public async Task<BasicResponse> BeneficiaryTransfer(BeneficiaryTransferRequestDTO request, long userId)
        {
            BasicResponse response;

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var beneficiary = await _beneficiaryDAO.FindByReference(request.BeneficiaryReference);
            if (beneficiary == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            var transferRequest = new AuthenticatedTransferRequest
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = beneficiary.AccountId,
                DestinationAccountName = beneficiary.AccountName,
                DestinationBankCode = beneficiary.BankCode,
                Narration = request.Narration,
                Pin = request.Pin,
                ClientReference = request.ClientReference
            };

            response = await _transferService.Transfer(transferRequest, userId);

            return response ;
        }

        public async Task<BasicResponse> Deactivate(string reference)
        {
            var response  = new BasicResponse(false);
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

        public async Task<PayloadResponse<IEnumerable<GetBeneficiariesResponseDTO>>> GetBeneficiaries(long userId)
        {
            var response = new PayloadResponse<IEnumerable<GetBeneficiariesResponseDTO>>(false);
            var beneficiaries = await _beneficiaryDAO.FindByUserId(userId);

            if (beneficiaries.Count() <= 0)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<GetBeneficiariesResponseDTO>>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            List<GetBeneficiariesResponseDTO> beneficiariesList = new List<GetBeneficiariesResponseDTO>();

            foreach (var beneficiary in beneficiaries)
            {
                var eachBeneficiary = new GetBeneficiariesResponseDTO
                {
                    BeneficiaryAccountName = beneficiary.AccountName,
                    BeneficiaryAccountId = beneficiary.AccountId,
                    BeneficiaryReference = beneficiary.Reference
                };

                beneficiariesList.Add(eachBeneficiary);
            }

            response.IsSuccessful = true;
            response.SetPayload(beneficiariesList);
            return response;
        }
    }
}
