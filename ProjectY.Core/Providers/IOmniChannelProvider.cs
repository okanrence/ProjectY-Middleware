using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IOmniChannelProvider
    {
        Task<BasicResponse> ReserveProfile(string phoneNumber, string firstName, string lastName, string middleName);
        Task<BasicResponse> ActivateProfile(string phoneNumber, string pin, string password, SecretQuestion[] questions);
    }
}
