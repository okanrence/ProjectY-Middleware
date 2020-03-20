using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ICustomerDAO
    {
        Task<long> Add(Customer customer);
        Task<IList<Customer>> GetAllCustomers();
        Task<Customer> GetCustomerById(long customerId);
        Task<Customer> GetCustomerByEmail(string customerEmail);
        Task<Customer> GetCustomerByPhoneNumber(string phoneNumber);
        Task<Customer> GetCustomerByOnboardingStatus(OnboardingStatus onBoardingStatus);
        Task UpdateCustomer(Customer customer);
    }
}
