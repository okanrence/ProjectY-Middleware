using ProjectY.Middleware.Processors.BankBranchServices;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICardService
    {
        Task<PayloadResponse<CardResponseDTO>> RequestCard(Shared.DTOs.CardRequest request, long userId);
        Task<PayloadResponse<IEnumerable<CardRequestStatusDTO>>> GetCardRequests(long userId);
        Task<PayloadResponse<IEnumerable<StateDTO>>> GetStatesAsync();
        Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesAsync(string stateCode);
        Task<BasicResponse> BlockCard(Shared.DTOs.BlockCardRequest request, long userId );
    }
}
