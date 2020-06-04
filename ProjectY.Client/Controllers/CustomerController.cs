using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/customer")]
    public class CustomerController : RootController
    {
        private readonly ILogger<CustomerController> _logger;
        private readonly IUserService _service;

        public CustomerController(ILogger<CustomerController> logger, IUserService customerService)
        {
            _logger = logger;
            _service = customerService;
        }

        ///// <summary>
        ///// Create New Pin
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPut("pin/create")]
        //[ProducesResponseType(StatusCodes.Status200OK)]

        //[ServiceFilter(typeof(AuthFilter))] 
        //public async Task<IActionResult> AddPin([FromBody] CreatePinDTO request, [FromQuery] AuthenticatedUserDTO user)
        //{
        //    var result = await _service.AddPin(user.UserId, request);
        //    if (!result.IsSuccessful)
        //    {
        //        return CreateResponse(result.Error, result.FaultType);
        //    }
        //    return Ok();
        //}

        /// <summary>
        /// Check if customer has set up pin
        /// </summary>
        /// <returns></returns>
        [HttpGet("pin/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetPinStatus([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetPinStatus(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Change User's Pin
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("pin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> ChangePin([FromBody] ChangePinDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePin(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Change User's Password
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePassword(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate Pin Reset
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("password/reset")]
        [ProducesResponseType(typeof(InitiatePasswordResetResponseDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> InitiatePasswordReset(InitiatePasswordResetRequestDTO request)
        {
            var result = await _service.InitiatePasswordReset(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete Password Reset
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("password/reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CompletePasswordReset(CompletePasswordResetDTO request)
        {
            var result = await _service.CompletePasswordReset(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate Pin Reset
        /// </summary>
        /// <returns></returns>
        [HttpPost("pin/reset")]
        [ProducesResponseType(typeof(InitiatePinResetResponseDTO), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> InitiatePinReset([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.InitiatePinReset(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete Pin Reset
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("pin/reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> CompletePinReset([FromBody] CompletePinResetDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CompletePinReset(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
