// using ProjectY.Middleware.Core.Models;
// using System;
// using System.Collections.Generic;
// using System.Text;
// using System.Threading.Tasks;

using ProjectY.Middleware.Core.Models;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ICustomerDAO
    { 
        //Method names do not need to contain "Customer". eg GetByPhoneNumber(string phoneNumber)
        Task<long> Add(Customer customer);
        Task<Customer> GetById(long Id); 
        Task<Customer> GetByEmail(string email); 
        Task<Customer> FindByPhoneNumber(string phoneNumber);
        Task<Customer> GetByOnboardingStatus(OnboardingStatus onboardingStatus);
        Task Update(Customer customer);
    }
}
