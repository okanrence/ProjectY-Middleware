using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO.Implementations
{
    public class UserActivityDAO : BaseConnection, IUserActivityDAO
    {
        public UserActivityDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(UserActivity userActivity)
        {

            string sql = @"INSERT INTO UserActivityLogs (UserId,Activity,ActivityDate,ActivityResult,ResultDescription) 
                            VALUES 
                          (@UserId,@Activity,@ActivityDate,@ActivityResult,@ResultDescription)";

            await _dbConnection.ExecuteAsync(sql, userActivity, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<UserActivity>> GetUserActivities(long userId)
        {
            var sql = @"SELECT * FROM UserActivityLogs c WHERE c.UserId = @UserId ORDER BY ActivityDate DESC";
            return await _dbConnection.QueryAsync<UserActivity>(sql, new UserActivity { UserId = userId }, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
