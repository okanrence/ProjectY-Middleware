using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class UserDAO : BaseConnection, IUserDAO
    {

        public UserDAO(IDbConnection connection) : base(connection)
        {
        }
        public async Task<long> Add(User user)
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
                                @FailedLoginCount,
                                @ProfileStatus,
                                @OnboardingStatus
                            );
                             SELECT SCOPE_IDENTITY()";

            var customerCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, user, UnitOfWorkSession?.GetDbTransaction());
            return customerCreated;
        }

        public async Task<User> FindByEmail(string email)
        {
            var result  = await _dbConnection.
                        QueryFirstOrDefaultAsync<User>
                        ("SELECT * FROM Users c WHERE c.EmailAddress = @EmailAddress",
                          new User { EmailAddress = email }
                        );

            return result;
        }

        public async Task<User> Find(long Id)
        {
            return await _dbConnection.
                         QueryFirstOrDefaultAsync<User>
                         ("SELECT * FROM Users c WHERE c.Id = @Id",
                           new User { Id = Id }
                         );
        }


        public async Task<User> FindByPhoneNumber(string phoneNumber)
        {
          var result = await _dbConnection.
                QueryFirstOrDefaultAsync<User>
                ("SELECT * FROM Users c WHERE c.PhoneNumber = @PhoneNumber",
                   new User { PhoneNumber = phoneNumber }
                );


            return result;
        }

        public async Task<User> FindByUsername(string username)
        {
            //if (_dbConnection.State == ConnectionState.Closed) _dbConnection.Open();
            var result =  await _dbConnection.
                QueryFirstOrDefaultAsync<User>
                ("SELECT * FROM Users c WHERE c.Username = @Username",
                   new User { Username = username }
                );

            return result;
        }

        public async Task<bool> UsernameIsAvailable(string username)
        {
            //if (_dbConnection.State == ConnectionState.Closed) _dbConnection.Open();
            return await _dbConnection.QueryFirstOrDefaultAsync<string>("SELECT username FROM Users c WHERE c.Username = @Username",
                   new User { Username = username }) == null;
        }

        public async Task Update(User user)
        {
            string sql = @"UPDATE Users 
                          SET   BVN = @BVN, 
                                AccountNumber = @AccountNumber,
                                Pin = @Pin,
                                PinSalt = @PinSalt,
                                Password = @Password,
                                PasswordSalt = @PasswordSalt,
                                LastLogin = @LastLogin,
                                Cif = @Cif,
                                FailedLoginCount = @FailedLoginCount,
                                ProfileStatus = @ProfileStatus,
                                OnboardingStatus = @OnboardingStatus
                          WHERE Id = @Id";

            await _dbConnection.ExecuteAsync(sql, user, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<bool> BvnIsRegistered(string bvn)
        {
            var result = await _dbConnection.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users c WHERE c.Bvn = @Bvn",
                   new User { Bvn = bvn }) != null;

            return result;
        }

        public async Task<User> FindByCustomerId(string customerId)
        {
            var result = await _dbConnection.
                QueryFirstOrDefaultAsync<User>
                ("SELECT * FROM Users c WHERE c.Cif = @Cif",
                   new User { Cif = customerId }
                );
            return result;
        }
    }
}
