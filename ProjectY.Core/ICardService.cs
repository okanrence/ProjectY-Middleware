using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICardService
    {
        Task<BasicResponse> RequestCard(CardRequest request, long userId);
        Task<PayloadResponse<IEnumerable<CardRequestStatusDTO>>> GetCardRequests(long userId);
        Task<PayloadResponse<IEnumerable<CustomerCardsDto>>> GetCustomerCards(long userId);
        Task<BasicResponse> BlockCard(BlockCardRequest request, long userId );
    }
}
