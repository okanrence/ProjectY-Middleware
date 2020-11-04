using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared.Enums;

namespace ProjectY.Middleware.Client.Controllers
{
    [ApiController]
    [Route("api/v1/notification")]
    public class NotificationsController : RootController
    {
        private readonly INotificationService _service;
        public NotificationsController(INotificationService service)
        {
            _service = service;
        }
        /// <summary>
        /// Send otp to user
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <param name="notificationType"></param>
        /// <param name="notificationMode"></param>
        /// <returns></returns>
        [HttpGet("test")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> SendOtp([FromQuery] string emailAddress, [FromQuery] NotificationType notificationType, [FromQuery] NotificationMode notificationMode)
        {
            var user = new User()
            {
                AccountNumber = "2034290703",
                PhoneNumber = "08029039468",
                EmailAddress = emailAddress,
                FirstName = "Olanrewaju"
            };
            await _service.SendNotification(user, notificationType, notificationMode);

            return Ok();
        }

    }
}
