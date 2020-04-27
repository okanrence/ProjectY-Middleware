using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/wallet")]
    public class WalletController : RootController
    {
        private readonly IWalletService _service;

        public WalletController(IWalletService service)
        {
            _service = service;
        }

        /// <summary>
        /// Verify account number of customer to be linked to wallet
        /// </summary>
        /// <param name="request"></param>
        ///  <param name="user"></param>
        /// <returns></returns>
        [HttpPost("fund")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> FundWallet([FromBody] FundWalletRequestDTO request, AuthenticatedUserDTO user)
        {
            var result = await _service.FundWallet(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}