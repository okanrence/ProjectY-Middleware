using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Utilities;
using System.Threading.Tasks;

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
        /// Get all accounts belonging to customer
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetUserAccounts([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetUserAccountsAsync(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Create account exclusion
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> AddExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.AddExclusionAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Remove account exclusion.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpDelete("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> RemoveExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.RemoveExclusionAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}