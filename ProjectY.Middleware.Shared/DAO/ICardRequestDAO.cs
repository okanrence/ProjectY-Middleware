using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface ICardRequestDAO
    {
        Task<long> Add(Models.CardRequest complaint);
        Task Update(Models.CardRequest complaint);
        Task<IEnumerable<Models.CardRequest>> FindByUserId(long userId);
        Task<Models.CardRequest> Find(long id);
    }
}
