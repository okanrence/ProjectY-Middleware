using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/otp")]
    public class OtpController : RootController
    {
        private readonly IOtpService _service;
        public OtpController(IOtpService service)
        {
            _service = service;
        }
        /// <summary>
        /// Sent otp to user
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("send")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpDTO request)
        {
            var result = await _service.SendOtp(request.PhoneNumber, request.OtpPurpose);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }

        /// <summary>
        /// validate otp set
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("validate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOtp([FromBody] ValidateOtpDTO request)
        {
            var result = await _service.ValidateOtp(request.PhoneNumber, request.Otp, request.OtpPurpose);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }


    }
}
