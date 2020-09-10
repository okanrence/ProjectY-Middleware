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
    [Route("api/v1/onboarding")]
    public class OnboardingController : RootController
    {
        private readonly IOnboardingService _service;
        private readonly ILogger<OnboardingController> _logger;
        private readonly IUserActivityService _userActivityService;

        public OnboardingController(IOnboardingService service, ILogger<OnboardingController> logger, IUserActivityService userActivityService)
        {
            _service = service;
            _logger = logger;
            _userActivityService = userActivityService;
        }

        /// <summary>
        /// Initiate Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> InitiateOnboarding([FromBody] InitiateOnboardingRequestDTO request)
        {
            var result = await _service.InitiateOnboardingAsync(request);
            if (!result.IsSuccessful)
            {
            _ = _userActivityService.AddByUsername(
                   request.Username, "Initiated onboarding",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Complete Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CompleteOnboarding([FromBody] CompleteOnboardingDTO request)
        {
            var result = await _service.CompleteOnboardingAsync(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Completed onboarding",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Add Photo
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("photo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddPhoto([FromBody] PhotoDTO request)
        {
            var result = await _service.AddPhoto(request);

            _ = _userActivityService.AddByUsername(
                   request.Username, "Added Photo",
                   result.IsSuccessful ? UserActivityResult.Successful.ToString() : UserActivityResult.Failed.ToString(),
                   result.Error?.Description);

            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }


        /// <summary>
        /// Validate BVN
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("bvn/validate")]
        [ProducesResponseType(typeof(BvnDetailsDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateBvn([FromBody] ValidateBvnDTO request)
        {
            var result = await _service.ValidateBvnAsync(request.Bvn, request.DateOfBirth);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Validate Customer Card 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("card/validate")]
        [ProducesResponseType(typeof(ValidateAccountResponseDTO), StatusCodes.Status200OK)]

        public async Task<IActionResult> ValidateAccount([FromBody] ValidateAccountRequestDTO request)
        {
            var result = await _service.ValidateAccountAsync(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Check username availability
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        [HttpGet("username/status")]
        public async Task<IActionResult> UsernameIsAvailable([FromQuery] string username) {         
            var result = await _service.UsernameIsAvailableAsync(username);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
