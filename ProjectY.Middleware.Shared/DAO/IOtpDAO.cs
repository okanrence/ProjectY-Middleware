using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IOtpDAO : IBaseConnection
    {
        Task Add(Otp otp);
        Task Deactivate(string phoneNumber, OtpPurpose purpose);
        Task<Otp> Find(string phoneNumber, OtpPurpose purpose);
        Task Update(Otp otp);
    }
}
