using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class OtpDAO : BaseConnection, IOtpDAO
    {

        public OtpDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task Add(Otp otp)
        {
            try
            {


                string query = @"INSERT INTO OTPs
                             (userid,
                              salt,
                              code,
                              datecreated,
                              purpose)
                            VALUES
                            (
                              @UserId,
                              @Salt,
                              @Code,
                              @DateCreated,
                              @Purpose)";

                await _dbConnection.ExecuteAsync(query, otp, UnitOfWorkSession?.GetDbTransaction());
            }
            catch (Exception e)
            {

            }
        }

        public async Task Delete(long id)
        {
            string query = @"DELETE FROM OTPs WHERE id = @id";
            await _dbConnection.ExecuteAsync(query, new { id }, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Otp> Find(string userId, OtpPurpose purpose)
        {
            var query = @"SELECT * FROM OTPs WHERE userId = @userId AND purpose = @purpose";
            return await _dbConnection.QuerySingleOrDefaultAsync<Otp>(query, new { userId, purpose });
        }

        public async Task Update(Otp otp)
        {
            string query = @"UPDATE OTPs
                             SET code = @Code,
                                 salt = @Salt,
                                 datecreated = @DateCreated
                             WHERE id = @Id";
            await _dbConnection.ExecuteAsync(query, new { otp.Code, otp.Salt, otp.Id, otp.DateCreated },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}

