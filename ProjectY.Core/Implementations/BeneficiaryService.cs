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
        private readonly ITransferBeneficiaryDAO _beneficiaryDAO;
        private readonly IMessageProvider _messageProvider;

        public BeneficiaryService(ITransferBeneficiaryDAO beneficiaryDAO, IMessageProvider messageProvider)
        {
            _beneficiaryDAO = beneficiaryDAO;
            _messageProvider = messageProvider;
        }

        public async Task<BasicResponse> DeactivateAsync(string reference)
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

        public async Task<PayloadResponse<IEnumerable<GetBeneficiariesResponseDTO>>> GetBeneficiariesAsync(long userId)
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
