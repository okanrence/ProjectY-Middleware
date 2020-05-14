using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public class OnboardingDAO : BaseConnection, IOnboardingDAO
    {
        public IUserDAO _customerDAO;
        public OnboardingDAO(IDbConnection connection) : base(connection)
        {
                                                                         
        }

        public async Task<long> Add(Onboarding request)
        {
            var sql = @"INSERT INTO Onboarding
                            (FirstName,
                             LastName,
                             MiddleName,
                             PhoneNumber,
                             DateCreated,
                             OnboardingStatus,
                             IsExistingCustomer,
                             Username,
                             Bvn,
                             Reference,
                             EmailAddress,
                             Gender,
                             Title,
                             AccountNumber,
                             DeviceId
                             )
                             VALUES 
                             (
                                @FirstName,
                                @LastName,
                                @MiddleName,
                                @PhoneNumber,
                                @DateCreated,
                                @OnboardingStatus,
                                @IsExistingCustomer,
                                @Username,
                                @Bvn,
                                @Reference,
                                @EmailAddress,
                                @Gender,
                                @Title,
                                @AccountNumber,@DeviceId
                            );";

            var customerId = await _dbConnection.ExecuteAsync(sql, request, UnitOfWorkSession?.GetDbTransaction());
            return customerId;
        }

        public async Task<Onboarding> FindByPhoneNumber(string phoneNumber)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Onboarding>("SELECT * FROM Onboarding c WHERE c.PhoneNumber = @PhoneNumber",
                   new Onboarding { PhoneNumber = phoneNumber });
        }

        public async Task<Onboarding> FindByDevice(string deviceId)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Onboarding>("SELECT * FROM Onboarding c WHERE c.DeviceId = @DeviceId", new Onboarding {  DeviceId = deviceId });
        }

        public async Task<bool> UsernameIsAvailable(string username)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<string>("SELECT username FROM Onboarding c WHERE c.Username = @Username",
                   new Onboarding { Username = username }) == null;
        }
        public async Task<Onboarding> FindByUsername(string username)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Onboarding>("SELECT * FROM Onboarding c WHERE c.Username = @Username",
                   new Onboarding { Username = username });
        }

        public async Task Update(Onboarding onboarding)
        {
            string sql = @"UPDATE Onboarding 
                          SET   OnboardingStatus = @OnboardingStatus
                          WHERE DeviceId = @DeviceId";

            await _dbConnection.ExecuteAsync(sql, onboarding, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
