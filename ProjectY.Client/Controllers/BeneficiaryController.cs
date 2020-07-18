using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;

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
        /// Handles request to get all beneficiaries for a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("transfers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetBeneficiaries([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetBeneficiariesAsync(user.UserId);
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
            var result = await _service.DeactivateAsync(beneficiaryReference);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
