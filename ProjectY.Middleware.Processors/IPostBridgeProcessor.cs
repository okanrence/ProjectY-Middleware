using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors.PostBridge;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IPostBridgeProcessor
    {
        Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCardsAsync(string accountNumber);
        Task<BasicResponse> BlockCard(string accountNumber, string panPrefix, string panSuffix);
        Task<BasicResponse> ValidateCardAsync(string accountNumber, string panPrefix, string panSuffix, string pin);
        Task<PayloadResponse<IEnumerable<CustomerCardsDto>>> GetCardsOnAccountsAsync(string[] accountNumbers);
    }
}
