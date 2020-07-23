using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Services
{
    public class UserActivityService : IUserActivityService
    {
        readonly IUserActivityDAO _userActivityDAO;
        private readonly IUserDAO _userDAO;
        private readonly ILogger _logger;

        public UserActivityService(IUserDAO userDAO, IUserActivityDAO userActivityDAO,
            ILogger<UserActivityService> logger)
        {
            _userActivityDAO = userActivityDAO;
            _userDAO = userDAO;
            _logger = logger;
        }

        public async Task Add(long userId, string activityType, string activityResult, string resultDescription)
        {
            try
            {
                var userActivity = new UserActivity()
                {
                    Activity = activityType,
                    ActivityDate = DateTime.Now,
                    ActivityResult = activityResult,
                    ResultDescription = string.IsNullOrEmpty(resultDescription) ? "N/A" : resultDescription,
                    UserId = userId
                };
                await _userActivityDAO.Add(userActivity);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error creating activity log for user {0}. Action = {1}. Result = {2}",
                    new object[] { userId, activityType, activityResult });
            }
        }

        public async Task AddByUsername(string username, string activityType, string actvityResult, string resultDescription)
        {
            var user = await _userDAO.FindByUsername(username);
            if (user != null)
            {
                var userActivity = new UserActivity()
                {
                    Activity = activityType,
                    ActivityDate = DateTime.Now,
                    ActivityResult = actvityResult,
                    ResultDescription = string.IsNullOrEmpty(resultDescription) ? "N/A" : resultDescription,
                    UserId = user.Id
                };

                await _userActivityDAO.Add(userActivity);

            }
        }
    }
}
