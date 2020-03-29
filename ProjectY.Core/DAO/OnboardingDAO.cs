using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public class OnboardingDAO : BaseConnection, IOnboardingDAO
    {
        public ICustomerDAO _customerDAO;
        public OnboardingDAO(IDbConnection connection, ICustomerDAO customerDAO) : base(connection)
        {
            _customerDAO = customerDAO;                                                                 
        }
        public async Task<bool> CustomerOnboarded(string phoneNumber)
        {
            var customer = await _customerDAO.FindByPhoneNumber(phoneNumber);
            if (customer == null)
            {
                return false;
            }
            return true;
        }

        public async Task<OnboardingModel> GetFromOnboardingTable(string phoneNumber)
        {
            return await _dbConnection.
                QueryFirstOrDefaultAsync<OnboardingModel>
                ("SELECT * FROM Onboarding WHERE PhoneNumber = @PhoneNumber",
                  new { PhoneNumber = phoneNumber }
                );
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
                            );
                             SELECT SCOPE_IDENTITY()";

            var customerId = await _connection.QueryFirstOrDefaultAsync(sql, request, UnitOfWorkSession?.GetDbTransaction());
            return customerId;
        }

        public async Task UpdateOnboardingStatus(InitiateOnboardingDTO initiateOnboardingDTO)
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

            await _dbConnection.ExecuteAsync(sql, initiateOnboardingDTO, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
