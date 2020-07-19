using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class JobDAO : BaseConnection, IJobDAO
    {
        public JobDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(Job job)
        {
            string query = @" INSERT INTO Jobs
                                 (UserId,
                                  Data,
                                  Frequency,
                                  Type,
                                  Status,
                                  LastKnownStatus,
                                  LastKnownStatusMessage,
                                  PreferredDayOfTheWeek,
                                  PreferredDayOfTheMonth,
                                  PreferredExecutionDate,
                                  CheckSum, 
                                  CheckSumSalt,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,
                                  @Data,
                                  @Frequency,
                                  @Type,
                                  @Status,
                                  @LastKnownStatus,
                                  @LastKnownStatusMessage,
                                  @PreferredDayOfTheWeek,
                                  @PreferredDayOfTheMonth,
                                  @PreferredExecutionDate,
                                  @CheckSum, 
                                  @CheckSumSalt,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            return await _dbConnection.QueryFirstOrDefaultAsync<long>(query, job, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task Update(Job job)
        {
            string query = @"UPDATE Jobs
                             SET Status = @Status,
                                 LastKnownStatus = @LastKnownStatus,
                                 LastKnownStatusMessage = @LastKnownStatusMessage,
                                 DateUpdated = @DateUpdated
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { job.Id, job.Status, job.LastKnownStatus, job.LastKnownStatusMessage, job.DateUpdated},
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
