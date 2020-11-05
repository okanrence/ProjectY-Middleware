using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/account")]
    public class AccountController : RootController
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }



        /// <summary>
        /// Get all accounts belonging to a customer
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BankAccountDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetUserAccounts([FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetUserAccountsAsync(user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Get recent transaction history on account
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("{accountNumber}/transactions")]
        [ProducesResponseType(typeof(IEnumerable<StatementRecordDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetRecentTransactions([FromRoute] string accountNumber, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetStatement(user.UserId, accountNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Get transaction history with date-range
        /// </summary>
        /// <param name="tranId"></param>
        /// <param name="tranDate"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpGet("{tranId}/{tranDate}/{accountNumber}/transaction")]
        [ProducesResponseType(typeof(IEnumerable<StatementRecordDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetTransactions([FromRoute] string tranId, [FromRoute] string tranDate, [FromRoute] string accountNumber, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetTransactionDetails(user.UserId, tranId, tranDate, accountNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Get transaction history with date-range
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("transactions")]
        [ProducesResponseType(typeof(IEnumerable<StatementRecordDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        public async Task<IActionResult> GetTransactions([FromBody] StatementRequestDTO request,  [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetStatement(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Send statement to customer
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("statement")]
        [ProducesResponseType(typeof(IEnumerable<StatementRecordDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Requested account statement" })]
        public async Task<IActionResult> SendStatement([FromBody] StatementRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.SendStatement(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }


        /// <summary>
        /// Download pdf statement
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("statement/pdf")]
        [ProducesResponseType(typeof(PdfStatementResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Requested pdf statement" })]
        public async Task<IActionResult> GetPdfStatement([FromBody] StatementRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.GetPdfStatement(user.UserId, request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Create account exclusion
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Created account exclusion" })]
        public async Task<IActionResult> AddExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.AddExclusionAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Remove account exclusion.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpDelete("exclusion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Removed accout exclusion" })]
        public async Task<IActionResult> RemoveExclusion([FromBody] AccountExclusionRequestDTO request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.RemoveExclusionAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }
    }
}