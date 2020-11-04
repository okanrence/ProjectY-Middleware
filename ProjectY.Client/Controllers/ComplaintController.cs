using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/complaint")]
    public class ComplaintController : RootController
    {
        private readonly IComplaintService _service;
        public ComplaintController(IComplaintService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get the status of a complaint
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("status")]
        [ProducesResponseType(typeof(ComplaintStatusResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetComplaintStatus([FromBody] ComplaintStatusRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetComplaintStatus(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get all complaints belonging to a customer
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ComplaintDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetUserAccounts([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetAllComplaintsAsync(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get all complaints with a date range belonging to a customer
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("range")]
        [ProducesResponseType(typeof(IEnumerable<ComplaintDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetComplaintsRange([FromBody] DateRangeDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetComplaintsRangeAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Creates a complaint
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("create")]
        [ProducesResponseType(typeof(CreateComplaintResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Created complaint" })]
        public async Task<IActionResult> CreateComplaint([FromBody] CreateComplaintRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.CreateComplaint(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}
