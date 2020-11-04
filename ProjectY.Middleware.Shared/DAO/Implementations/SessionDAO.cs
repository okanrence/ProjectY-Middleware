using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Shared.DAO
{
    public class SessionDAO : BaseConnection, ISessionDAO
    {
        public SessionDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task<long> Add(Session session)
        {
            string query = @"INSERT INTO Session
                            (
                             UserId,
                             AuthToken,
                             DeviceId,
                             DateCreated
                            )
                            VALUES
                             (
                              @UserId,
                              @AuthToken,
                              @DeviceId,
                              @DateCreated
                             );
                             SELECT SCOPE_IDENTITY()";

            var sessionId = await _dbConnection.QueryFirstOrDefaultAsync<long>(query, session, UnitOfWorkSession?.GetDbTransaction());
            return sessionId;
        }

        public async Task<Session> FindByUserId(long userId)
        {
            var result = await _dbConnection.QueryFirstOrDefaultAsync<Session>("SELECT * FROM Session s WHERE s.UserId = @UserId",
                   new Session { UserId = userId });

            return result;
        }

        public async Task<Session> FindByAuthToken(string AuthToken)
        {
            if (_dbConnection.State != ConnectionState.Open) _dbConnection.Open();
            var result = await _dbConnection.QueryFirstOrDefaultAsync<Session>("SELECT * FROM Session s WHERE s.AuthToken = @AuthToken",
                   new Session { AuthToken = AuthToken });
            //_dbConnection.Close();
            return result;
        }

        public async Task Delete(string AuthToken)
        {
            string query = @"DELETE FROM Session WHERE AuthToken = @AuthToken";
            await _dbConnection.ExecuteAsync(query, new { AuthToken }, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task DeleteByUserId(long userId)
        {
            string query = @"DELETE FROM Session WHERE UserId = @UserId";
            await _dbConnection.ExecuteAsync(query, new { userId }, UnitOfWorkSession?.GetDbTransaction());
        }

    }
}
