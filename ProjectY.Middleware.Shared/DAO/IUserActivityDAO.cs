using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IUserActivityDAO
    {
        Task Add(UserActivity userActivity);
        Task<IEnumerable<UserActivity>> GetUserActivities(long userId);
    }
}
