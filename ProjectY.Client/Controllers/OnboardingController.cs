using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OnboardingController : RootController
    {
        private readonly IOnboardingService _service;
        public OnboardingController(IOnboardingService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> InitiateOnboarding([FromBody] InitiateOnboardingDTO request)
        {
            var result = await _service.InitiateOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("completeonboarding")]
        public async Task<IActionResult> CompleteOnboarding([FromBody] CompleteOnboardingRequestDTO request)
        {
            var result = await _service.CompleteOnboarding(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return CreatedAtAction("CompleteOnboarding", result);
        }

        [HttpGet("bvn/validate")]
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
