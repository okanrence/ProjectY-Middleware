using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class PaymentDAO : BaseConnection, IPaymentDAO
    {
        public PaymentDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(Payment payment)
        {
            string query = @" INSERT INTO Payments
                                 (UserId,
                                  SourceAccountNumber,
                                  DestinationAccountNumber,
                                  DestinationBankCode,
                                  Amount,
                                  Narration,
                                  BillerId,
                                  PaymentCode,
                                  ClientReference,
                                  ServerReference,
                                  PaymentStatus,
                                  PaymentType,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,
                                  @SourceAccountNumber,
                                  @DestinationAccountNumber,
                                  @DestinationBankCode,
                                  @Amount,
                                  @Narration,
                                  @BillerId,
                                  @PaymentCode,
                                  @ClientReference,
                                  @ServerReference,
                                  @PaymentStatus,
                                  @PaymentType,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            return await _dbConnection.QueryFirstOrDefaultAsync<long>(query, payment, UnitOfWorkSession?.GetDbTransaction());

        }
        public async Task Update(Payment payment)
        {

            string query = @"UPDATE Payments
                             SET PaymentStatus = @PaymentStatus,
                                 ErrorCode = @ErrorCode
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { payment.Id, payment.PaymentStatus, payment.ErrorCode },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
 }
