using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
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
        public OnboardingController(IOnboardingService service)
        {
            _service = service;
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> OnboardCustomer([FromBody] InitiateOnboardingDTO request)
        {
            var result = await _service.InitiateOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }

        [HttpPut("complete")]
        public async Task<IActionResult> OnboardCustomer([FromBody] CompleteOnboardingRequestDTO request)
        {
            var result = await _service.CompleteOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpPost("bvn/verify")]
        public async Task<IActionResult> ValidateBvn([FromQuery] string bvn, [FromQuery] string dateOfBirth)
        {
            var result = await _service.ValidateBvn(bvn, dateOfBirth);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }

        
    }
}
