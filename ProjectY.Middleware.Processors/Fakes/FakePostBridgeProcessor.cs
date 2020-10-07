using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakePostBridgeProcessor : IPostBridgeProcessor
    {
        public Task<BasicResponse> BlockCard(string accountNumber, string panPrefix, string panSuffix)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCardsAsync(string accountNumber)
        {
            var result = new List<AccountCardsDTO>
            {
                new AccountCardsDTO  {  CardPan = "23424209429729879113",  CardStatus = 1 },
                new AccountCardsDTO  {  CardPan = "23424209429729879112",  CardStatus = 1 }
            };

            var response = new PayloadResponse<IEnumerable<AccountCardsDTO>>(true);
            response.SetPayload(result);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<CustomerCardsDto>>> GetCardsOnAccountsAsync(string[] accountNumbers)
        {
            var result = new List<CustomerCardsDto>
            {
                new CustomerCardsDto  {  MaskedPan = "2342 42XX XXXX XXXX 9113" },
                new CustomerCardsDto  {  MaskedPan = "2342 42XX XXXX XXXX 9112" },
                new CustomerCardsDto  {  MaskedPan = "2342 42XX XXXX XXXX 9115" },
            };

            var response = new PayloadResponse<IEnumerable<CustomerCardsDto>>(true);
            response.SetPayload(result);
            return Task.FromResult(response);
        }

        public Task<BasicResponse> ValidateCardAsync(string accountNumber, string prefix, string suffix, string pin)
        {
            return Task.FromResult(new BasicResponse(true));
        }
    }
}