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
    [Route("api/v1/beneficiary")]
    public class BeneficiaryController : RootController
    {
        private readonly IBeneficiaryService _service;
        public BeneficiaryController(IBeneficiaryService beneficiaryService)
        {
            _service = beneficiaryService;
        }

        /// <summary>
        /// Handles request to transfer to a beneficiary
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("transfer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> BeneficiaryTransfer([FromBody] BeneficiaryTransferRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.BeneficiaryTransfer(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Handles request to get all beneficiaries for a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("get/all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetBeneficiaries([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetBeneficiaries(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Handles request to deactivate a beneficiaries for a user
        /// </summary>
        /// <param name="beneficiaryReference"></param>
        /// <returns></returns>
        [HttpPut("deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> DeactivateBeneficiary([FromBody] string beneficiaryReference)
        {
            var result = await _service.Deactivate(beneficiaryReference);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
