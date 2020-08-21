using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/beneficiary")]
    public class BeneficiaryController : RootController
    {
        private readonly IBeneficiaryService _service;
        public BeneficiaryController(IBeneficiaryService beneficiaryService)
        {
            _service = beneficiaryService;
        }

        /// <summary>
        /// Handles request to add a new beneficiary for a user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Added beneficiary" })]
        public async Task<IActionResult> AddBeneficiary([FromBody] AddBeneficiaryRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.AddBeneficiaryAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Handles request to get all beneficiaries for a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("transfers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetBeneficiaries([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetBeneficiariesAsync(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Handles request to deactivate a beneficiaries for a user
        /// </summary>
        /// <param name="beneficiaryReference"></param>
        /// <returns></returns>
        [HttpPut("deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Deactivated beneficiary" })]
        public async Task<IActionResult> DeactivateBeneficiary([FromBody] string beneficiaryReference)
        {
            var result = await _service.DeactivateAsync(beneficiaryReference);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
