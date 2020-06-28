using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.PostBridge;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IPostBridgeProcessor
    {
        Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCardsAsync(string accountNumber);
        Task<BasicResponse> ValidateCardAsync(string accountNumber, string panPrefix, string panSuffix, string pin);
    }
}
