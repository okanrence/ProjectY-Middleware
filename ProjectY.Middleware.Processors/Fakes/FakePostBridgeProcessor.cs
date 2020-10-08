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
        public Task<BasicResponse> BlockCard(string pan)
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
                new CustomerCardsDto  {  Pan = "5061098765321350321" },
                new CustomerCardsDto  {  Pan = "54992398765321359163" },
                new CustomerCardsDto  {  Pan = "4270118765321359145" },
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