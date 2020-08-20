using ProjectY.Middleware.Processors.BVNService;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeCardRequestProcessor : ICardRequestProcessor
    {
        public Task<PayloadResponse<CardResponseDTO>> RequestCard(CardRequestDTO cardRequestDTO)
        {
            var result = new PayloadResponse<CardResponseDTO>(true);
            result.SetPayload(new CardResponseDTO() { ConfirmationID = "VIA23020814094543730499" });
            return Task.FromResult(result);
        }
    }
}
