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
        Task Deactivate(string phoneNumber, OtpPurpose purpose);
        Task<Otp> Find(string phoneNumber, OtpPurpose purpose);
        Task Update(Otp otp);
    }
}
