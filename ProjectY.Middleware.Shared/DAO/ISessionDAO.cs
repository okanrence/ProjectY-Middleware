using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface ISessionDAO : IBaseConnection
    {
        Task<long> Add(Session session);
        Task<Session> FindByUserId(long userId);
        Task<Session> FindByAuthToken(string AuthToken);
        Task Delete(string AuthToken);
        Task DeleteByUserId(long userId);
    }
}
