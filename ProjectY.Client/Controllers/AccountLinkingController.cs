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
    public class AccountLinkingController : RootController
    {
        private readonly IAccountLinkingService _service;
        private readonly ILogger<AccountLinkingController> logger;

        public AccountLinkingController(IAccountLinkingService service, ILogger<AccountLinkingController> logger)
        {
            _service = service;
            this.logger = logger;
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
        public async Task<IActionResult> VerifyAccountNumber([FromBody] VerifyAccountNumberRequestDTO request)
        {
            logger.LogInformation("Account linking Information");
            logger.LogError("Account linking Information: ");

            var result = await _service.VerifyAccountNumber(request.AccountNumber);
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
        [HttpPost("linking/initiate")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> InitiateAccountLinking([FromBody] InitiateAccountLinkingRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            logger.LogInformation("Account linking Information");
            logger.LogError("Account linking Information: ");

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
        [HttpPut("linking/complete")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> CompleteAccountLinking([FromBody] CompleteAccountLinkingRequestDTO request)
        {
            logger.LogInformation("Account linking Information");
            logger.LogError("Account linking Information: ");

            var result = await _service.CompleteAccountLinking (request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}