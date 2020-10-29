using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/user")]
    public class UserController : RootController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _service;
        private readonly IUserActivityService _userActivityService;

        public UserController(ILogger<UserController> logger, IUserService customerService, IUserActivityService userActivityService)
        {
            _logger = logger;
            _service = customerService;
            _userActivityService = userActivityService;
        }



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
            var result = await _service.GetPinStatusAsync(user.UserId);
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Changed Pin" })]
        public async Task<IActionResult> ChangePin([FromBody] ChangePinDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePinAsync(user.UserId, request);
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Changed Password" })]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ChangePasswordAsync(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate Password Reset
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("password/reset")]
        [ProducesResponseType(typeof(InitiatePasswordResetResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> InitiatePasswordReset(InitiatePasswordResetRequestDTO request)
        {
            var result = await _service.InitiatePasswordResetAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Initiated password reset",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CompletePasswordReset(CompletePasswordResetDTO request)
        {
            var result = await _service.CompletePasswordResetAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Completed password reset",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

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
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Initiated Pin reset" })]
        public async Task<IActionResult> InitiatePinReset([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.InitiatePinResetAsync(user.UserId);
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Completed Pin reset" })]
        public async Task<IActionResult> CompletePinReset([FromBody] CompletePinResetDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CompletePinResetAsync(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate Secret Question Reset Using Card
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("questions/card/reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CardSecretQuestionReset(CardSecretQuestionResetRequestDTO request)
        {
            var result = await _service.CardSecreteQuestionResetAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Initiated SecretQuestion reset using card",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }


        /// <summary>
        /// Initiate Secret Question Reset Using Bvn
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("questions/bvn/reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BvnSecretQuestionReset(BvnSecretQuestionResetRequestDTO request)
        {
            var result = await _service.BvnSecreteQuestionResetAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Initiated SecretQuestion reset using Bvn",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }


        /// <summary>
        /// Complete Secret Question Reset
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("questions/reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CompleteSecretQuestionReset(CompleteSecretQuestionResetRequestDTO request)
        {
            var result = await _service.CompleteSecreteQuestionResetAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Completed SecretQuestion reset",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Get the list of devices profiled to a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("devices")]
        [ProducesResponseType(typeof(GetDevicesResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetDevices([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetDevicesAsync(user.UserId, user.DeviceId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Initiate Device Activation
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("device/activate")]
        [ProducesResponseType(typeof(InitiateDeviceActivationResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Initiated device activation" })]
        public async Task<IActionResult> InitiateActivateDevice([FromBody] InitiateDeviceActivationRequestDTO request)
        {
            var result = await _service.InitiateDeviceActivationAsync(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete Device Activation
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("device/activate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Completed device activation" })]
        public async Task<IActionResult> CompleteActivateDevice([FromBody] CompleteDeviceActivationRequestDTO request)
        {
            var result = await _service.CompleteDeviceActivationAsync(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Initiate Device Release
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("device/release")]
        [ProducesResponseType(typeof(InitiatePinResetResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Initiated device release" })]
        public async Task<IActionResult> InitiateDeviceRelease([FromBody] InitiateDeviceReleaseRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.InitiateDeviceReleaseAsync(request, user);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Complete Device Release
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("device/release")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Completed Device release" })]
        public async Task<IActionResult> CompleteDeviceRelease([FromBody] CompleteDeviceReleaseRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CompleteDeviceReleaseAsync(request, user);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Get a single secret question 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("question")]
        [ProducesResponseType(typeof(QuestionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetSingleSecretQuestion([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetSecretQuestionAsync(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}
