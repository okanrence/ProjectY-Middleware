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
    [Route("api/cards")]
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
        [HttpGet("request")]
        [ProducesResponseType(typeof(IEnumerable<CardRequestStatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
        /// Get all complaints belonging to a customer
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("request")]
        [ProducesResponseType(typeof(IEnumerable<CardRequest>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> RequestCard([FromBody] CardRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.RequestCard(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
