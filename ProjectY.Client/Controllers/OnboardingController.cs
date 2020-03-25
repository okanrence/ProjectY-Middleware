using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OnboardingController : ControllerBase
    {
        private readonly IOnboardingService _service;
        public OnboardingController(IOnboardingService service)
        {
            _service = service;
        }

        [HttpGet("{bvn}")]
        public async Task<IActionResult> BVNOnboarding(string bvn, DateTime dateofBirth)
        {
            var ans = await _service.ValidateBvn(bvn, dateofBirth);
            return Ok(ans);
        }
    }
}