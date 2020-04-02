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
    public class UserSessionDAO : BaseConnection, IUserSessionDAO
    {
        public UserSessionDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task<long> Add(Session session)
        {
            string query = @"INSERT INTO Session
                            (
                             PhoneNumber,
                             SessionToken,
                             DateCreated
                            )
                            VALUES
                             (
                              @PhoneNumber,
                              @SessionToken,
                              @DateCreated
                             );
                             SELECT CAST(SCOPE_IDENTITY() as long)";

            var sessionId = await _dbConnection.QueryFirstOrDefaultAsync<long>(query, session, UnitOfWorkSession?.GetDbTransaction());
            return sessionId;
        }

        public async Task<Session> FindByPhoneNumber(string phoneNumber)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Session>("SELECT * FROM Session s WHERE s.PhoneNumber = @PhoneNumber",
                   new Session { PhoneNumber = phoneNumber });
        }

        public async Task Delete(LogoutRequestDTO logoutRequestDTO)
        {
            string query = @"DELETE FROM Session WHERE PhoneNumber = @PhoneNumber AND SessionToken = @SessionToken";
            await _dbConnection.ExecuteAsync(query, logoutRequestDTO, UnitOfWorkSession?.GetDbTransaction());
        }

    }
}
