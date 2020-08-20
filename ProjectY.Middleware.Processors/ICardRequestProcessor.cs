using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface ICardRequestProcessor
    {
        Task<PayloadResponse<CardResponseDTO>> RequestCard(CardRequestDTO cardRequestDTO);
    }
}
