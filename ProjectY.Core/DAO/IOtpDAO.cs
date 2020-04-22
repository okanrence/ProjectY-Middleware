using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IOtpDAO : IBaseConnection
    {
        Task Add(Otp otp);
        Task Deactivate(string userId, OtpPurpose purpose);
        Task<Otp> Find(string userId, OtpPurpose purpose);
        Task Update(Otp otp);
    }
}
