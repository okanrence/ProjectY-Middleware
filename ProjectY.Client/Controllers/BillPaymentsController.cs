using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/bills")]
    public class BillPaymentsController : RootController
    {
        private readonly IBillPaymentService _service;
        private readonly ILogger<BillPaymentsController> logger;

        public BillPaymentsController(IBillPaymentService service,ILogger<BillPaymentsController> logger)
        {
            _service = service;
            this.logger = logger;
        }

        /// <summary>
        /// Perform bill payment
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("pay")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Paid bill" })]
        public async Task<IActionResult> PayBills([FromBody] AuthenticatedBillPayment request, [FromQuery] AuthenticatedUserDTO user)
        {
            logger.LogInformation($"BILLPAY {nameof(request)} => {Util.SerializeAsJson(request)}");
            var result = await _service.PayBillAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

       

        /// <summary>
        /// Perform Bill Payment to a beneficiary
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("pay/beneficiary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Paid beneficiary bill" })]
        public async Task<IActionResult> PayBeneficiary([FromBody] BeneficiaryBillPayment request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.PayBeneficiaryAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Perform airtime recharge
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("airtime")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Bought airtime" })]
        public async Task<IActionResult> BuyAirtime([FromBody] AuthenticatedAirtimeRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.BuyAirtimeAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        /// <summary>
        /// Perform airtime recharge to a self
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("airtime/self")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ServiceFilter(typeof(AuthFilter))]
        [TypeFilter(typeof(UserActivityFilter), Arguments = new object[] { "Recharged self" })]
        public async Task<IActionResult> BuySelfAirtime([FromBody] AirtimeRequest request, [FromQuery] AuthenticatedUserDTO user)
        {
            var result = await _service.BuySelfAirtimeAsync(request, user.UserId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }


        /// <summary>
        /// Get biller categories
        /// </summary>
        /// <returns></returns>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(IEnumerable<CategoryDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _service.GetBillerCategoriesAsync();
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get Airtime billers
        /// </summary>
        /// <returns></returns>
        [HttpGet("airtime")]
        [ProducesResponseType(typeof(IEnumerable<AirtimeBillerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAirtimeBillers()
        {
            var result = await _service.GetAirtimeBillersAsync();
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }


        /// <summary>
        /// Get billers by category
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [HttpGet("{categoryId}/billers")]
        [ProducesResponseType(typeof(IEnumerable<BillerDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBillers([FromRoute] string categoryId)
        {
            var result = await _service.GetBillersAsync(categoryId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get billers products by biller
        /// </summary>
        /// <param name="billerId"></param>
        /// <returns></returns>
        [HttpGet("{billerId}/products")]
        [ProducesResponseType(typeof(IEnumerable<BillerProductDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBillerProducts([FromRoute] string billerId)
        {
            var result = await _service.GetBillerProductsAsync(billerId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

        /// <summary>
        /// Get billers products by biller
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet("{customerId}/validate")]
        [ServiceFilter(typeof(AuthFilter))]
        [ProducesResponseType(typeof(IEnumerable<CustomerValidationDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateCustomer([FromRoute] string customerId)
        {
            var result = await _service.ValidateCustomerAsync(customerId);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result.GetPayload());
        }

    }
}
