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
            try
            {
                string query = @" INSERT INTO AccountLinking
                                 (AccountNumber,
                                  AccountPhoneNumber,
                                  UserId,
                                  LinkedStatus,
                                  Reference,
                                  )
                                VALUES
                                ( 
                                  @AccountNumber,
                                  @AccountPhoneNumber,
                                  @UserId,
                                  @isactive,
                                  @LinkedStatus,
                                  @Reference
                                )";

                await _dbConnection.ExecuteAsync(query, accountLinking, UnitOfWorkSession?.GetDbTransaction());
            }
            catch (Exception e)
            {

            }
        }

        public async Task<AccountLinking> FindByReference(string reference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<AccountLinking>("SELECT * FROM AccountLinking WHERE Reference = @Reference",
                   new AccountLinking { Reference = reference });
        }

        public async Task Update(AccountLinking accountLinking)
        {
            string query = @"UPDATE AccountLinking
                             SET LinkedStatus = @LinkedStatus
                                WHERE Reference = @Reference";
            await _dbConnection.ExecuteAsync(query, new { accountLinking.LinkedStatus, accountLinking.Reference },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
