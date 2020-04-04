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

        public CustomerDAO(IDbConnection connection) : base(connection)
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
                            );
                             SELECT CAST(SCOPE_IDENTITY() as long)";

            var customerCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, customer, UnitOfWorkSession?.GetDbTransaction());
            return customerCreated;
        }

        public async Task<Customer> FindByEmail(string email)
        {
            return await _dbConnection.
                        QueryFirstOrDefaultAsync<Customer>
                        ("SELECT * FROM Customers c WHERE c.EmailAddress = @EmailAddress",
                          new Customer { EmailAddress = email }
                        );
        }

        public async Task<Customer> FindById(long Id)
        {
            return await _dbConnection.
                         QueryFirstOrDefaultAsync<Customer>
                         ("SELECT * FROM Customers c WHERE c.Id = @Id",
                           new Customer { Id = Id }
                         );
        }


        public async Task<Customer> FindByPhoneNumber(string phoneNumber)
        {
            return await _dbConnection.
                QueryFirstOrDefaultAsync<Customer>
                ("SELECT * FROM Customers c WHERE c.PhoneNumber = @PhoneNumber",
                   new Customer { PhoneNumber = phoneNumber }
    );
        }

        public async Task Update(Customer customer)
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
                                OnboardingStatus = @OnboardingStatus,
                                Pin = @Pin,
                                PinSalt = @PinSalt,
                                Password = @Password,
                                PasswordSalt = @PasswordSalt
                          WHERE Id = @Id";

            await _dbConnection.ExecuteAsync(sql, customer, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task UpdateLastLogin(Customer customer)
        {
            string sql = @"UPDATE Customers
                          SET   LastLogin = @LastLogin
                          WHERE PhoneNumber = @PhoneNumber";

            await _dbConnection.ExecuteAsync(sql, customer, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task UpdatePin(Customer customer)
        {
            string sql = @"UPDATE Customers
                          SET   Pin = @Pin,
                                PinSalt = @PinSalt,
                          WHERE PhoneNumber = @PhoneNumber";

            await _dbConnection.ExecuteAsync(sql, customer, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
