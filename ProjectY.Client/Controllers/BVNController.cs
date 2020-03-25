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
    [Route("[controller]")]
    public class BVNController : RootController
    {
        private readonly IOnboardingService _onboardingService;
        public BVNController(IOnboardingService onboardingService)
        {
            _onboardingService = onboardingService;
        }
        [HttpGet("validate")]
        public async Task<IActionResult> ValidateBvn([FromQuery] string bvn, [FromQuery] string dateOfBirth)
        {
            var result = await _onboardingService.ValidateBvn(bvn, dateOfBirth);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }
    }
}