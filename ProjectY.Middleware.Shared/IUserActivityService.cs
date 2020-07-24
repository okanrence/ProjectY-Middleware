using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface IUserActivityService
    {
        Task Add(long userId, string activityType, string actvityResult, string resultDescription);
        Task AddByUsername(string username, string activityType, string actvityResult, string resultDescription);
    }
}
