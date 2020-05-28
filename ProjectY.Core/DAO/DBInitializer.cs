using Dapper;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Tests
{
    public interface IDbInitializer
    {
        Task TruncateTables();
        Task<long> SeedUser();
        Task SeedSecreteQuestion(long userId);
    }
    public class DbInitializer : BaseConnection, IDbInitializer
    {
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private static User _user;
        private static SecretQuestion[] _secretQuestions;
        public DbInitializer(IDbConnection connection, ISecretQuestionDAO secretQuestionDAO) : base(connection)
        {
            _secretQuestionDAO = secretQuestionDAO;
            _user = FakeTestData.NewUser().Result;
            _secretQuestions = FakeTestData.NewSecreteQuestions().Result;
        }

        public async Task SeedSecreteQuestion(long userId)
        {
            _secretQuestions[0].UserId = userId;
            _secretQuestions[1].UserId = userId;
            await _secretQuestionDAO.AddMany(_secretQuestions);
        }

        public async Task<long> SeedUser()
        {
            var sql = @"INSERT INTO Users
                            (
                                BVN, 
                                AccountNumber,
                                FirstName, 
                                LastName, 
                                MiddleName, 
                                Username, 
                                EmailAddress, 
                                DateOfBirth, 
                                Gender, 
                                Title, 
                                PhoneNumber, 
                                DateCreated,
                                Password,
                                PasswordSalt,
                                Pin,
                                PinSalt,
                                FailedLoginCount,
                                ProfileStatus,
                                OnboardingStatus
                             )
                             VALUES 
                             (
                                @BVN, 
                                @AccountNumber,
                                @FirstName, 
                                @LastName, 
                                @MiddleName, 
                                @Username, 
                                @EmailAddress, 
                                @DateOfBirth, 
                                @Gender, 
                                @Title, 
                                @PhoneNumber, 
                                @DateCreated,
                                @Password,
                                @PasswordSalt,
                                @Pin,
                                @PinSalt,
                                @FailedLoginCount,
                                @ProfileStatus,
                                @OnboardingStatus
                            );
                             SELECT SCOPE_IDENTITY()";

            var customerCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, _user, UnitOfWorkSession?.GetDbTransaction());
            return customerCreated;
        }

        public async Task TruncateTables()
        {
            var sql = @"TRUNCATE TABLE SecretQuestions; 
                        --TRUNCATE TABLE Users";
            //add other tables here
            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
            await _dbConnection.ExecuteAsync(sql);
        }
    }
}
