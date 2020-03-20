using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class CustomerDAO : BaseConnection, ICustomerDAO
    {

        public CustomerDAO(IDbConnection connection)  : base(connection)
        {
        }
        public async Task<long> Add(Customer customer)
        {
            var sql = @"INSERT INTO Customers
                            (
                                BVN, 
                                FirstName, 
                                LastName, 
                                MiddleName, 
                                EmailAddress, 
                                DateOfBirth, 
                                Gender, 
                                Title, 
                                PhoneNumber, 
                                DateCreated, 
                                OnboardingStatus 
                             )
                             VALUES 
                             (
                                @BVN, 
                                @FirstName, 
                                @LastName, 
                                @MiddleName, 
                                @EmailAddress, 
                                @DateOfBirth, 
                                @Gender, 
                                @Title, 
                                @PhoneNumber, 
                                @DateCreated, 
                                @OnboardingStatus
                            );
                             SELECT SCOPE_IDENTITY()";

            var customerCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, customer, UnitOfWorkSession?.GetDbTransaction());
            return customerCreated;
        }

       
        public async Task<IList<Customer>> GetAllCustomers()
        {
            var customers = await _dbConnection.QueryAsync<Customer>("SELECT * FROM Customers");

            return customers.ToList();
        }

        public async Task<Customer> GetCustomerByEmail(string customerEmail)
        {
            return await _dbConnection.
                        QueryFirstOrDefaultAsync<Customer>
                        ("SELECT * FROM Customers c WHERE c.EmailAddress = @EmailAddress",
                          new Customer { EmailAddress = customerEmail }
                        );
        }

        public async Task<Customer> GetCustomerById(long customerId)
        {
            return await _dbConnection.
                         QueryFirstOrDefaultAsync<Customer>
                         ("SELECT * FROM Customers c WHERE c.Id = @Id",
                           new Customer { Id = customerId }
                         );
        }

        public async Task<Customer> GetCustomerByOnboardingStatus(OnboardingStatus onboardingStatus)
        {
            return await _dbConnection.
                QueryFirstOrDefaultAsync<Customer>
                ("SELECT * FROM Customers c WHERE c.OnboardingStatus = @OnboardingStatus",
                  new Customer { OnboardingStatus = onboardingStatus }
                );
        }

        public async Task<Customer> GetCustomerByPhoneNumber(string phoneNumber)
        {
            return await _dbConnection.
                QueryFirstOrDefaultAsync<Customer>
                ("SELECT * FROM Customers c WHERE c.PhoneNumber = @PhoneNumber",
                   new Customer { PhoneNumber = phoneNumber }
    );
        }

        public async Task UpdateCustomer(Customer customer)
        {
            string sql = @"UPDATE Customers 
                          SET   BVN = @BVN, 
                                FirstName = @FirstName, 
                                LastName = @LastName, 
                                MiddleName = @MiddleName, 
                                EmailAddress = @EmailAddress, 
                                DateOfBirth = @DateOfBirth, 
                                Gender = @Gender, 
                                Title = @Title, 
                                PhoneNumber = @PhoneNumber, 
                                DateCreated = @DateCreated, 
                                OnboardingStatus = @OnboardingStatus
                          WHERE Id = @Id";

            await _dbConnection.ExecuteAsync(sql, customer, UnitOfWorkSession?.GetDbTransaction());
        }

     }
}
