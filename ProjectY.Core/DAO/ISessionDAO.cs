using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ISessionDAO : IBaseConnection
    {
        Task<long> Add(Session session);
        Task<Session> FindByPhoneNumber(string PhoneNumber);
        Task<Session> FindByAuthToken(string AuthToken);
        Task Delete(string AuthToken);
        Task DeleteByPhoneNumber(string PhoneNumber);
    }
}
