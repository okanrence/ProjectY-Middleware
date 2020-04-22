using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.PostBridge;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IPostBridgeProvider
    {
        Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCards(string accountNumber);
        Task<BasicResponse> ValidateCard(string accountNumber, string panPrefix, string panSuffix, string pin);
    }
}
