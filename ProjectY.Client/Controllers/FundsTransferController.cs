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
    [Route("api/v1/transfer")]
    public class FundsTransferController : RootController
    {
        private readonly ILogger<FundsTransferController> _logger;
        private readonly ITransferService _service;

        public FundsTransferController(ILogger<FundsTransferController> logger, ITransferService transferService)
        {
            _logger = logger;
            _service = transferService;
        }

        /// <summary>
        /// Perform bank transfers
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("others")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> Transfer([FromBody] AuthenticatedTransferRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.Transfer(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Perform transfers to self accounts
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("self")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> SelfTransfer([FromBody] TransferRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.SelfTransfer(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Get the name of an account number
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="bankCode"></param>
        /// <returns></returns>
        [HttpGet("account/name")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetAccountName([FromBody] string accountNumber, string bankCode)
        {
            var result = await _service.GetAccountName(accountNumber, bankCode);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}
