using Dapper;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Tests
{
    public interface IDbInitializer
    {
        Task TruncateTables();
        Task<List<long>> SeedUser();
        Task SeedSecreteQuestion(long userId);
        Task SeedDevice(long userId);
    }
    public class DbInitializer : BaseConnection, IDbInitializer
    {
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private static Device _device;
        private static List<User> _user;
        private static SecretQuestion[] _secretQuestions;
        public DbInitializer(IDbConnection connection, 
                             ISecretQuestionDAO secretQuestionDAO, 
                             IDeviceDAO deviceDAO) : base(connection)
        {
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;

            _user = FakeTestData.NewUser().Result;
            _secretQuestions = FakeTestData.NewSecreteQuestions().Result;
            _device = FakeTestData.NewDevice();
        }

        public async Task SeedDevice(long userId)
        {
            _device.UserId = userId;
            await _deviceDAO.Add(_device);
        }
        public async Task SeedSecreteQuestion(long userId)
        {
            _secretQuestions[0].UserId = userId;
            _secretQuestions[1].UserId = userId;
            await _secretQuestionDAO.AddMany(_secretQuestions);
        }

        public async Task<List<long>> SeedUser()
        {
            var createdUsersId = new List<long>();

            var token = base.UnitOfWorkSession?.GetDbTransaction();

            foreach (var user in _user)
            {
                var sql = @"INSERT INTO Users
                            (
                                BVN, AccountNumber, FirstName, LastName, MiddleName, Username, EmailAddress, DateOfBirth, 
                                Gender, Title, PhoneNumber, DateCreated, Password, PasswordSalt, Pin, PinSalt,
                                FailedLoginCount, ProfileStatus, OnboardingStatus
                             )
                             VALUES 
                             (
                                @BVN, @AccountNumber, @FirstName, @LastName, @MiddleName, @Username, @EmailAddress, @DateOfBirth, 
                                @Gender, @Title, @PhoneNumber, @DateCreated, @Password, @PasswordSalt, @Pin, @PinSalt,
                                @FailedLoginCount, @ProfileStatus, @OnboardingStatus
                            );
                             SELECT SCOPE_IDENTITY()";

                 createdUsersId.Add( await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, user, token));
            }
            return createdUsersId;
        }

        public async Task TruncateTables()
        {
            var sql = @"TRUNCATE TABLE SecretQuestions;
                        TRUNCATE TABLE Devices; 
                        TRUNCATE TABLE Otps; 
                        TRUNCATE TABLE Documents;
                        TRUNCATE TABLE Session;
                        TRUNCATE TABLE Users";
            //add other tables here
            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
            await _dbConnection.ExecuteAsync(sql);
        }
    }
}
