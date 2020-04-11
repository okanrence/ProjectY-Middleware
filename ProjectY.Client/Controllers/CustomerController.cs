using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Core.DTOs;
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
        private readonly ICustomerService _service;

        public CustomerController(ILogger<CustomerController> logger, ICustomerService customerService)
        {
            _logger = logger;
            _service = customerService;
        }

        [HttpPut("pin/create")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> AddPin([FromBody] CreatePinDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.AddPin(user.PhoneNumber, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpGet]
        [Route("pin/status")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetPinStatus([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetPinStatus(user.PhoneNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPut]
        [Route("change/pin")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> ChangePin([FromBody] ChangePinDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePin(user.PhoneNumber, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPut]
        [Route("change/password")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePassword(user.PhoneNumber, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPost]
        [Route("reset/password/initiate")]
        public async Task<IActionResult> InitiatePasswordReset(InitiatePasswordResetRequestDTO request)
        {
            var result = await _service.InitiatePasswordReset(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        [HttpPut]
        [Route("reset/password/complete")]
        public async Task<IActionResult> CompletePasswordReset(CompletePasswordResetDTO request)
        {
            var result = await _service.CompletePasswordReset(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpGet]
        [Route("reset/pin/initiate")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> InitiatePinReset([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.InitiatePinReset(user.PhoneNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        [HttpPut]
        [Route("reset/pin/complete")]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> CompletePinReset([FromBody] CompletePinResetDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CompletePinReset(user.PhoneNumber, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
