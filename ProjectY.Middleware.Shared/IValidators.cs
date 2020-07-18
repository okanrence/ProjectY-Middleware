using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface IValidators
    {
        Task<bool> IsValidPaswordAsync(string password);
        Task<bool> IsValidPinAsync(string pin);
        Task<bool> IsValidDobAsync(DateTime? DOB);
    }
}
