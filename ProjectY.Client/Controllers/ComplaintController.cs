using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/complaint")]
    public class ComplaintController : RootController
    {
        private readonly IComplaintManagementService _service;
        public ComplaintController(IComplaintManagementService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get the status of a complaint
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("status")]
        [ProducesResponseType(typeof(ComplaintStatusResponseDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetComplaintStatus([FromBody] ComplaintStatusRequestDTO request)
        {
            var result = await _service.GetComplaintStatus(request);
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
        /// <returns></returns>
        [HttpPost("create")]
        [ProducesResponseType(typeof(CreateComplaintResponseDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateComplaint([FromBody] CreateComplaintRequestDTO request)
        {
            var result = await _service.CreateComplaint(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }
    }
}
