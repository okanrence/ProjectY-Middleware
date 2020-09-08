using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/bank-utility")]
    public class BankUtilityController : RootController
    {
        private readonly IBankUtilityService _service;
        public BankUtilityController(IBankUtilityService bankUtilityService)
        {
            _service = bankUtilityService;
        }

        /// <summary>
        /// Request to get list of states
        /// </summary>
        /// <returns></returns>
        [HttpGet("states")]
        [ProducesResponseType(typeof(IEnumerable<StateDTO>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetStates()
        {
            var result = await _service.GetStatesAsync();
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Request to get list of branches per state
        /// </summary>
        /// <returns></returns>
        [HttpGet("state/branches/{stateCode}")]
        [ProducesResponseType(typeof(IEnumerable<BranchDTO>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetBranches([FromRoute] string stateCode)
        {
            var result = await _service.GetBranchesAsync(stateCode);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}
