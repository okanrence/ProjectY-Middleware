using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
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
        Task<BasicResponse> BlockCard(Shared.DTOs.BlockCardRequest request, long userId );
    }
}
