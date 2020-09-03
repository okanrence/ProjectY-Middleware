using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Processors.BankBranchServices;
using ProjectY.Middleware.Shared.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/cards")]
    public class CardsController : RootController
    {
        private readonly ICardService _service;
        public CardsController(ICardService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get the status of requests
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("requests")]
        [ProducesResponseType(typeof(IEnumerable<CardRequestStatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetCardRequests( [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetCardRequests(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Request for card
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("request")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse),StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "requested card" })]

        public async Task<IActionResult> RequestCard([FromBody] CardRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.RequestCard(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Block Card
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("block")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "blocked card" })]

        public async Task<IActionResult> BlockCard([FromBody]BlockCardRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.BlockCard(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Request to get list of states
        /// </summary>
        /// <returns></returns>
        [HttpGet("states")]
        [ProducesResponseType(typeof(IEnumerable<StateDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]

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
        [HttpPost("state/branches")]
        [ProducesResponseType(typeof(IEnumerable<BranchDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]

        public async Task<IActionResult> GetBranches([FromBody] string stateCode)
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
