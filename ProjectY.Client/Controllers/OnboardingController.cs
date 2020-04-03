using System;
using System.Threading.Tasks;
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

        [HttpPost("initiate")]
        public async Task<IActionResult> OnboardCustomer([FromBody] InitiateOnboardingDTO request)
        {
            logger.LogInformation("Test Information");
            logger.LogError("Test Information");
            var result = await _service.InitiateOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPut("complete")]
        public async Task<IActionResult> OnboardCustomer([FromBody] CompleteOnboardingDTO request)
        {
            var result = await _service.CompleteOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPost("bvn/verify")]
        public async Task<IActionResult> ValidateBvn([FromBody] ValidateBvnDTO request)
        {
            var result = await _service.ValidateBvn(request.Bvn, request.DateOfBirth);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        
    }
}
