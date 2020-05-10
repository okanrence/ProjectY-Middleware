using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public class AccountLinkingDAO : BaseConnection, IAccountLinkingDAO
    {
        public AccountLinkingDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(AccountLinking accountLinking)
        {

            string query = @" INSERT INTO AccountLinking
                                 (AccountNumber,
                                  AccountPhoneNumber,
                                  UserId,
                                  Status,
                                  Reference,
                                  CheckSum,
                                  CheckSumSalt
                                  )
                                VALUES
                                ( 
                                  @AccountNumber,
                                  @AccountPhoneNumber,
                                  @UserId,
                                  @Status,
                                  @Reference,
                                  @CheckSum,
                                  @CheckSumSalt
                                )";

            await _dbConnection.ExecuteAsync(query, accountLinking, UnitOfWorkSession?.GetDbTransaction());

        }
        public async Task<AccountLinking> FindByAccountNumber(string accountnumber)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<AccountLinking>("SELECT * FROM AccountLinking WHERE AccountNumber = @AccountNumber",
                   new AccountLinking { AccountNumber = accountnumber });
        }

        public async Task<AccountLinking> FindByReference(string reference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<AccountLinking>("SELECT * FROM AccountLinking WHERE reference = @reference",
                 new AccountLinking { Reference = reference });
        }

        public async Task<IEnumerable<AccountLinking>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<AccountLinking>("SELECT * FROM AccountLinking WHERE UserId = @UserId AND LinkedStatus = 2",
                   new AccountLinking { UserId = userId });
        }

        public async Task Update(AccountLinking accountLinking)
        {
            string query = @"UPDATE AccountLinking
                             SET Status = @Status
                                WHERE Reference = @Reference";
            await _dbConnection.ExecuteAsync(query, new { accountLinking.Status, accountLinking.Reference },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
