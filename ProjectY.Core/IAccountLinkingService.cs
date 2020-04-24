using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IAccountLinkingService
    {
        Task<PayloadResponse<VerifyAccountNumberResponseDTO>> VerifyAccountNumber(string accountNumber);
        Task<PayloadResponse<object>> InitiateAccountLinking(long userId, InitiateAccountLinkingRequestDTO request);
        Task<BasicResponse> CompleteAccountLinking(CompleteAccountLinkingRequestDTO request);
    }
}
