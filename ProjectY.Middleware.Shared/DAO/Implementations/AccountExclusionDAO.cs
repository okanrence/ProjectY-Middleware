using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class AccountExclusionDAO : BaseConnection, IAccountExclusionDAO
    {
        public AccountExclusionDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(AccountExclusion AccountExclusion)
        {
            var query = @"INSERT INTO AccountExclusions
                           (UserId,
                            AccountNumber,
                            IsActive,
                            DateCreated
                           )
                          VALUES
                          (@UserId,
                           @AccountNumber,
                           @IsActive,
                           @DateCreated
                            )";
            await _dbConnection.ExecuteAsync(query, AccountExclusion, UnitOfWorkSession?.GetDbTransaction());
        }

     

        public async Task<AccountExclusion> Find(long userId, string accountNumber)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<AccountExclusion>(@"SELECT * FROM AccountExclusions WHERE AccountNumber = @accountNumber and UserId = @userId",
                 new { accountNumber, userId });
        }

        public async Task<IEnumerable<AccountExclusion>> Find(long userId)
        {
            return await _dbConnection.QueryAsync<AccountExclusion>(@"SELECT * FROM AccountExclusions WHERE UserId = @userId and IsActive = 1",
                 new { userId });
        }
        public async Task Update(AccountExclusion AccountExclusion)
        {
            var query = @"UPDATE AccountExclusions
                          SET  IsActive = @IsActive, DateUpdated = @DateUpdated
                          WHERE id = @Id";
            await _dbConnection.ExecuteAsync(query, AccountExclusion, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
