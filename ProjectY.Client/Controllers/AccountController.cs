using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/account")]
    public class AccountController : RootController
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }

        /// <summary>
        /// Verify account number of customer to be linked to wallet
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("verify")]
        [ProducesResponseType(typeof(VerifyAccountNumberResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> VerifyAccountNumber([FromBody] VerifyAccountNumberRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.VerifyAccountNumber(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Initiate account linking by verifing card details.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("link")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> InitiateAccountLinking([FromBody] InitiateAccountLinkingRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.InitiateAccountLinking(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete account linking.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("link")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> CompleteAccountLinking([FromBody] CompleteAccountLinkingRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CompleteAccountLinking (user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// returns detail list of accounts that has been linked to wallet.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("linked")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetLinkedAccountDetails([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetLinkedAccountDetails(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}