using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/transfer")]
    public class TransferController : RootController
    {
        private readonly ITransferService _service;


        public TransferController(ITransferService transferService)
        {
            _service = transferService;
        }

        /// <summary>
        /// Perform bank transfers
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Transferred to others" })]
        public async Task<IActionResult> Transfer([FromBody] AuthenticatedTransfer request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.TransferAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Perform transfers to self accounts
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("self")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Transferred to self" })]
        public async Task<IActionResult> SelfTransfer([FromBody] SelfTransferDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.SelfTransferAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Perform scheduled and recurring transfers
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("scheduled")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> ScheduledTransfer([FromBody] ScheduledPaymentRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.ScheduledTransferAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Handles request to transfer to a beneficiary
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("beneficiary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Transferred to beneficiary" })]
        public async Task<IActionResult> BeneficiaryTransfer([FromBody] BeneficiaryTransferRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.BeneficiaryTransferAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Perform Multiple transfers
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("multiple")]
        [ProducesResponseType(typeof(MultipleTransferResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Transferred multiple" })]
        public async Task<IActionResult> MultiTransfer([FromBody] MultipleTransferRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.MultipleTransferAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get the name of an account number
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="bankCode"></param>
        /// <returns></returns>
        [HttpGet("enquiry/{accountNumber}/{bankCode}")]
        [ProducesResponseType(typeof(NameEnquiryResponseDTO), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetAccountName([FromRoute]string accountNumber, [FromRoute]string bankCode)
        {
            var result = await _service.GetAccountNameAsync(accountNumber, bankCode);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get list of other banks
        /// </summary>
        /// <returns></returns>
        [HttpGet("banks")]
        [ProducesResponseType(typeof(IEnumerable<OtherBankDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBanks()
        {
            var result = await _service.GetBanksAsync();
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get list of other banks by account number
        /// </summary>
        /// <returns></returns>
        [HttpGet("banks/{accountNumber}/decode")]
        [ProducesResponseType(typeof(IEnumerable<OtherBankDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBanks([FromRoute] string accountNumber)
        {
            var result = await _service.Decode(accountNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }



        /// <summary>
        /// Get list of payment schedules
        /// </summary>
        /// <returns></returns>
        [HttpGet("schedules")]
        [ProducesResponseType(typeof(IEnumerable<ScheduledPaymentsDTO>), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetSchedule([FromQuery] AuthenticatedUserDTO user, [FromQuery] ScheduleType? scheduleType = null)
        {
            var result = await _service.GetScheduledPaymentsAsync(user.UserId, scheduleType);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// deactivate a scheduled payment
        /// </summary>
        /// <returns></returns>
        [HttpPut("schedule/{reference}/deactivate")]
        [ProducesResponseType(typeof(IEnumerable<ScheduledPaymentsDTO>), StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> StopSchedule([FromRoute] string reference, [FromQuery] AuthenticatedUserDTO user)

        {
            var result = await _service.StopSchedule(reference, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}
