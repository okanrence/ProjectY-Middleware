using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthenticationController : RootController
    {
        private readonly IAuthenticationService _customerAuthentication;
        private readonly IUserActivityService _userActivityService;

        public AuthenticationController(IAuthenticationService customerAuthentication, IUserActivityService userActivityService)
        {
            _customerAuthentication = customerAuthentication;
            _userActivityService = userActivityService;
        }

        /// <summary>
        /// Login
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost()]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var result = await _customerAuthentication.LoginAsync(request);
            await _userActivityService.AddByUsername(
                    request.Username, "Logged in", 
                    result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                    result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Logout
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("logout")]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Logged out" })]
        public async Task<IActionResult> Logout([FromQuery] AuthenticatedUserDTO user)
        {
            await _customerAuthentication.Logout(user.UserId);
            return Ok();
        }
    }
}