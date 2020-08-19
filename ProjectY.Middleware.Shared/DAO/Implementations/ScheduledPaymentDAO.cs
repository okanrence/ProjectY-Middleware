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
    public class ScheduledPaymentDAO : BaseConnection, IScheduledPaymentDAO
    {
        public ScheduledPaymentDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(ScheduledPayment ScheduledPayment)
        {
            string query = @" INSERT INTO ScheduledPayments
                                 (UserId,Reference,
                                  PaymentDetails,
                                  StartDate,
                                  MaxIterations,
                                  CurrentIteration,
                                  ScheduleType,
                                  ScheduleFrequency,
                                  IsActive,
                                  CheckSum,
                                  CheckSumSalt,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,@Reference,
                                  @PaymentDetails,
                                  @StartDate,
                                  @MaxIterations,
                                  @CurrentIteration,
                                  @ScheduleType,
                                  @ScheduleFrequency,
                                  @IsActive,
                                  @CheckSum,
                                  @CheckSumSalt,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            return await _dbConnection.QueryFirstOrDefaultAsync<long>(query, ScheduledPayment, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<ScheduledPayment>> GetActiveSchedules(long UserId, ScheduleType ScheduleType)
        {
            string query = @"Select * from ScheduledPayments
                                WHERE ScheduleType = @ScheduleType and UserId = @UserId and IsActive = 1";
          return  await _dbConnection.QueryAsync<ScheduledPayment>(query, new { ScheduleType, UserId },
                UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<ScheduledPayment>> GetUserSchedules(long UserId)
        {
            string query = @"Select * from ScheduledPayments
                                WHERE  UserId = @UserId;";
            return await _dbConnection.QueryAsync<ScheduledPayment>(query, new { UserId },
                  UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<ScheduledPayment>> GetUserSchedules(long UserId, ScheduleType scheduleType)
        {
            string query = @"Select * from ScheduledPayments
                                WHERE  UserId = @UserId and ScheduleType = @ScheduleType;";
            return await _dbConnection.QueryAsync<ScheduledPayment>(query, new { UserId , scheduleType},
                  UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<ScheduledPayment> Find(long Id)
        {
            string query = @"Select * from ScheduledPayments
                                WHERE Id = @id";
            return await _dbConnection.QueryFirstOrDefaultAsync<ScheduledPayment>(query, new { Id },
                  UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<ScheduledPayment> FindByReference(string Reference)
        {
            string query = @"Select * from ScheduledPayments
                                WHERE Reference = @Reference";
            return await _dbConnection.QueryFirstOrDefaultAsync<ScheduledPayment>(query, new { Reference },
                  UnitOfWorkSession?.GetDbTransaction());
        }


        public async Task Update(ScheduledPayment ScheduledPayment)
        {
            string query = @"UPDATE ScheduledPayments
                             SET IsActive = @IsActive,
                                 CurrentIteration = @CurrentIteration
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { ScheduledPayment.Id, ScheduledPayment.IsActive, ScheduledPayment.CurrentIteration},
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
