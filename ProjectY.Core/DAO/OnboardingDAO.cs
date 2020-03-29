using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Core.DAO;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public class OnboardingDAO : BaseConnection, IOnboardingDAO
    {
        public ICustomerDAO _customerDAO;
        public OnboardingDAO(IDbConnection connection) : base(connection)
        {
                                                                         
        }

        public async Task<long> Add(Onboarding request)
        {
            var sql = @"INSERT INTO Onboarding
                            ( 
                                FirstName, 
                                LastName, 
                                MiddleName,
                                PhoneNumber, 
                                DateCreated, 
                                OnboardingStatus 
                             )
                             VALUES 
                             (
                                @FirstName, 
                                @LastName, 
                                @MiddleName, 
                                @PhoneNumber, 
                                @DateCreated, 
                                @OnboardingStatus
                            );";

            var customerId = await _dbConnection.ExecuteAsync(sql, request, UnitOfWorkSession?.GetDbTransaction());
            return customerId;
        }

        public async Task<Onboarding> FindByPhoneNumber(string phoneNumber)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Onboarding>("SELECT * FROM Onboarding c WHERE c.PhoneNumber = @PhoneNumber",
                   new Onboarding { PhoneNumber = phoneNumber });
        }

        public async Task Update(Onboarding onboarding)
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

            await _dbConnection.ExecuteAsync(sql, onboarding, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
