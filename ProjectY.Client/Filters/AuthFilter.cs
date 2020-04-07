using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Client.Filters
{
    public class AuthFilter : IAsyncActionFilter
    {
        private const string HEADER_KEY = "auth-token";
        readonly IAuthenticationService _service;
        private readonly ILogger _logger;
        private readonly IMessageProvider _messageProvider;

        public AuthFilter(IAuthenticationService Service, ILogger<AuthFilter> logger, IMessageProvider messageProvider)
        {
            _service = Service;
            _logger = logger;
            _messageProvider = messageProvider;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string token;
            if (!context.HttpContext.Request.Headers.TryGetValue(HEADER_KEY, out var headers))
            {
                context.Result = new ObjectResult(
                    new ErrorResponse
                    {
                        ErrorCode = ResponseCodes.INVALID_SESSION_TOKEN,
                        Description = _messageProvider.GetMessage(ResponseCodes.INVALID_SESSION_TOKEN)
                    })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                return;

            }

            token = headers.FirstOrDefault();

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    ErrorCode = ResponseCodes.INVALID_SESSION_TOKEN,
                    Description = _messageProvider.GetMessage(ResponseCodes.INVALID_SESSION_TOKEN)
                })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                return;
            }
            try
            {
                var response = await _service.ValidateSession(token);
                if (response.IsSuccessful)
                {
                    var user = response.GetPayload();
                    context.ActionArguments["user"] = user;
                    await next();
                }
                else
                {

                    context.Result = new ObjectResult(new ErrorResponse
                    {
                        ErrorCode = ResponseCodes.INVALID_SESSION_TOKEN,
                        Description = _messageProvider.GetMessage(ResponseCodes.INVALID_SESSION_TOKEN)
                    })
                    {
                        StatusCode = (int)HttpStatusCode.Unauthorized
                    };
                }

            }
            catch (Exception e)
            {
                _logger.LogError(e, "System error");
                var error = new ErrorResponse
                {
                    ErrorCode = ResponseCodes.GENERAL_ERROR,
                    Description = _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR)
                };
                context.Result = new ObjectResult(error)
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError
                };

            }



        }
    }
}
