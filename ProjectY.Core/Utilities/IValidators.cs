using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface IValidators
    {
        Task<bool> IsValidPasword(string password);
        Task<bool> IsValidPin(string pin);
        Task<bool> IsValidDOB(DateTime? DOB);
    }
}
