using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/customer")]
    public class CustomerController : RootController
    {
        private readonly ILogger<CustomerController> _logger;
        private readonly ICustomerDAO _customerDAO;
        private readonly ICustomerService _service;

        public CustomerController(
                    ILogger<CustomerController> logger, ICustomerDAO customerDAO, 
                    ICustomerService customerService)
        {
            _logger = logger;
            _customerDAO = customerDAO;
            _service = customerService;
        }

        //[HttpGet]
        //public IActionResult Register(Customer customer)
        //{
        //    return Ok(_customerDAO.Add(customer));
        //}

        [HttpPut("pin/create")]
        public async Task<IActionResult> AddPin([FromBody] CreatePinDTO request)
        {
            var result = await _service.AddPin(request);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok();
        }

        [HttpGet]
        [Route("pin/status")]
        public async Task<IActionResult> GetPinStatus([FromHeader] string PhoneNumber)
        {
            var result = await _service.GetPinStatus(PhoneNumber);
            if (!result.IsSuccessful)
            {
                return CreateResponse(result.Error, result.FaultType);
            }
            return Ok(result);
        }
    }
}
