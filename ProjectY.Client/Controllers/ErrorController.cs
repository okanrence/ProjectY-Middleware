using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Utilities;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    public class ErrorController : Controller
    {
        readonly IMessageProvider _provider;

        public ErrorController(IMessageProvider provider)
        {
            _provider = provider;
        }

        [Route("error/{code}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult HandleError(int code)
        {
            var response = new ErrorResponse
            {
                 ErrorCode = ResponseCodes.GENERAL_ERROR,
                 Description = _provider.GetMessage(ResponseCodes.GENERAL_ERROR)
            };
            return new ObjectResult(response)
            {
                StatusCode = code
            };
        }
    }
}