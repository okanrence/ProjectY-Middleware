// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using ProjectY.Middleware.Core.DAO;
// using ProjectY.Middleware.Core.Models;

// namespace ProjectY.Middleware.Client.Controllers
// {
//     [ApiController]
//     [Route("[controller]")]
//     public class CustomerController : ControllerBase
//     {
//         private readonly ILogger<CustomerController> _logger;
//         private readonly ICustomerDAO _customerDAO;

//         public CustomerController(ILogger<CustomerController> logger, ICustomerDAO customerDAO)
//         {
//             _logger = logger;
//             _customerDAO = customerDAO;
//         }

//         [HttpGet]
//         public IActionResult Register(Customer customer)
//         {
//           return Ok(_customerDAO.Add(customer));
//         }
//     }
// }
