using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/onboarding")]
    public class OnboardingController : RootController
    {
        private readonly IOnboardingService _service;
        private readonly ILogger<OnboardingController> logger;

        public OnboardingController(IOnboardingService service, ILogger<OnboardingController> logger)
        {
            _service = service;
            this.logger = logger;
        }

        /// <summary>
        /// Initiate Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> InitiateOnboarding([FromBody] InitiateOnboardingDTO request)
        {
            var result = await _service.InitiateOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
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
            var result = await _service.CompleteOnboarding(request);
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
        [HttpPost("bvn/verify")]
        [ProducesResponseType(typeof(BvnDetailsDTO), StatusCodes.Status200OK)]

        public async Task<IActionResult> ValidateBvn([FromBody] ValidateBvnDTO request)
        {
            var result = await _service.ValidateBvn(request.Bvn, request.DateOfBirth);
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
        [ProducesResponseType(typeof(ValidateAccountCardResponseDTO), StatusCodes.Status200OK)]

        public async Task<IActionResult> ValidateAccountCard([FromBody] ValidateAccountCardRequestDTO request)
        {
            var result = await _service.ValidateAccountCard(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

    }
}
