using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeCustomerDAO : ICustomerDAO
    {

        //fake customer values.... 
        Customer customer = new Customer()
        {
            BVN = "22212342217",
            FirstName = "Ciroma",
            MiddleName = "Bells",
            LastName = "Gold",
            EmailAddress = "ciroma@gmail.com",
            DateOfBirth = DateTime.Now,
            Gender = "Male",
            Title = "Mr",
            PhoneNumber = "08152652542",
            DateCreated = DateTime.Today,
        };

        public async Task<long> Add(Customer customer)
        {
            long customerCreated = 1;
            return await Task.FromResult( customerCreated);
        }

        public async Task<Customer> GetByEmail(string email)
        {
            return await Task.FromResult(customer);
        }

        public async Task<Customer> GetById(long Id)
        {
            return await Task.FromResult(customer);
        }

        public async Task<Customer> GetByOnboardingStatus(OnboardingStatus onboardingStatus)
        {
            return await Task.FromResult(customer);
        }

        public async Task<Customer> GetByPhoneNumber(string phoneNumber)
        {
            return await Task.FromResult(customer);
        }

        public Task Update(Customer customer)
        {
            return Task.CompletedTask;
        }
    }
}
