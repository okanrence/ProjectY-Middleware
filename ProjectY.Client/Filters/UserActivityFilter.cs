using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Client.Filters
{
    public class UserActivityFilter : IAsyncActionFilter
    {
        private readonly ILogger _logger;
        private readonly IUserActivityService _userActivityService;
        static readonly string successActivityResult = "Successful";
        static readonly string failedActivityResult = "Failed";

        public string ActivityType { get; set; }


        public UserActivityFilter(string activityType, ILogger<UserActivityFilter> logger, IUserActivityService userActivityService)
        {
            _userActivityService = userActivityService;
            _logger = logger;
            ActivityType = activityType;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var activityResult = string.Empty;
            string resultDescription = string.Empty;
            if (!context.ActionArguments.TryGetValue("user", out var userData))
            {
                context.Result = new BadRequestResult();
            }
            var user = userData as AuthenticatedUserDTO;
            if (user == null)
            {
                context.Result = new BadRequestResult();
            }
            var result = await next();
            if (result.Result is OkResult || result.Result is OkObjectResult)
            {
                activityResult = successActivityResult;
            }
            else if (result.Result is ObjectResult objectResult)
            {
                var x = (ErrorResponse)objectResult.Value;
                activityResult = failedActivityResult;
                resultDescription = x.Description;
            }
            _ = _userActivityService.Add(user.UserId, ActivityType, activityResult, resultDescription);
        }
    }
}
