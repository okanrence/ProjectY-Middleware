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
    public class AccountController : RootController
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }


        /// <summary>
        /// Initiate account linking by verifing card details.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetUserAccounts([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetUserAccounts(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete account linking.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> AddExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.AddExclusion(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Complete account linking.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpDelete("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> RemoveExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.RemoveExclusion(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}