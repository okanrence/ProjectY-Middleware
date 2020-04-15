using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/authentication")]
    public class AuthenticationController : RootController
    {
        private readonly IAuthenticationService _customerAuthentication;

        public AuthenticationController(IAuthenticationService customerAuthentication)
        {
            _customerAuthentication = customerAuthentication;
        }

        /// <summary>
        /// Login
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var response = await _customerAuthentication.Login(request);
            if (!response.IsSuccessful)
            {
                return CreateResponse(response.Error, response.FaultType);
            }
            return Ok(response.GetPayload());
        }

        /// <summary>
        /// Logout
        /// </summary>
        /// <param name="AuthToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout([FromHeader] string AuthToken)
        {
            await _customerAuthentication.Logout(AuthToken);
            return Ok();
        }
    }
}