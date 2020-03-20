using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ICustomerDAO
    { 
        //Method names do not need to contain "Customer". eg GetByPhoneNumber(string phoneNumber)
        Task<long> Add(Customer customer);
        Task<IList<Customer>> GetAllCustomers();  //NOT REQUIRED!. No one is gonna be selecting all customers in the table
        Task<Customer> GetCustomerById(long customerId); //This method signature should be Find(long id); 
        Task<Customer> GetCustomerByEmail(string customerEmail); 
        Task<Customer> GetCustomerByPhoneNumber(string phoneNumber);
        Task<Customer> GetCustomerByOnboardingStatus(OnboardingStatus onboardingStatus);
        Task UpdateCustomer(Customer customer);
    }
}
