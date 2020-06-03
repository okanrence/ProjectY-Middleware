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
    [Route("api/v1/funds/transfer")]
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
        /// Perform intrabank transfers
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("intrabank")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> IntraBankTransfer([FromBody] IntraBankTransferRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.IntraBankTransfer(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
