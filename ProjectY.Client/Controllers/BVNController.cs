using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BVNController : ControllerBase
    {
        private readonly IBVNIntegration _bvnIntegration;
        public BVNController(IBVNIntegration bvnIntegration)
        {
            _bvnIntegration = bvnIntegration;
        }

        [HttpPost("{bvn}")]
        public async Task<IActionResult> BVNOnboarding(string bvn, [FromBody]string dob)
        {
            var ans = await _bvnIntegration.GetCustomerCredentials(bvn);
            // if (dob != ans.Result.DateOfBirth)
            // {

            // }
            return Ok(ans);
        }
    }
}