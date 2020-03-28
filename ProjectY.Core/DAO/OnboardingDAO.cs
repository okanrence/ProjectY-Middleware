using System.Data;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;

namespace ProjectY.Core.DAO
{
    public class OnboardingDAO : BaseConnection, IOnboardingDAO
    {
        private readonly IDbConnection _connection;
        private readonly IOmniChannelProvider _omniChannelProvider;
        public OnboardingDAO(IDbConnection connection, IOmniChannelProvider omniChannelProvider) : base(connection)
        {
            _omniChannelProvider = omniChannelProvider;
            _connection = connection;
        }
        public async Task<Onboarding> FindByPhoneNumber(string PhoneNumber)
        {
            var sql = @"SELECT * FROM Onboarding WHERE PhoneNumber = @PhoneNumber";
            return await _connection.QueryFirstOrDefaultAsync<Onboarding>(sql, new { PhoneNumber },
                UnitOfWorkSession?.GetDbTransaction());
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

        public Task<bool> Update(Onboarding request)
        {
            //TODO: IMPLEMENT THIS
            throw new System.NotImplementedException();
        }
    }
}