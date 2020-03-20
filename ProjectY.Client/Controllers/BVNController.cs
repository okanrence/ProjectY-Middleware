using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core.DAO.BVN;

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
        [HttpGet("{bvn}")]
        public async Task<IActionResult> ValidateBVN(string bvn)
        {
            return Ok( await _bvnIntegration.GetBVN(bvn));
        }
    }
}