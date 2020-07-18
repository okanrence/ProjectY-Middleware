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
    public class TransferDAO : BaseConnection, ITransferDAO
    {
        public TransferDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(Transfer transfer)
        {
            string query = @" INSERT INTO Transfers
                                 (UserId,
                                  SourceAccountNumber,
                                  DestinationAccountNumber,
                                  DestinationBankCode,
                                  Amount,
                                  Narration,
                                  ClientReference,
                                  ServerReference,
                                  TransferStatus,
                                  TransferType,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,
                                  @SourceAccountNumber,
                                  @DestinationAccountNumber,
                                  @DestinationBankCode,
                                  @Amount,
                                  @Narration,
                                  @ClientReference,
                                  @ServerReference,
                                  @TransferStatus,
                                  @TransferType,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            return await _dbConnection.QueryFirstOrDefaultAsync<long>(query, transfer, UnitOfWorkSession?.GetDbTransaction());

        }

        public async Task AddMany(IEnumerable<Transfer> transfers)
        {

            var parameters = transfers.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@UserId", u.UserId, DbType.String, ParameterDirection.Input);
                tempParams.Add("@SourceAccountNumber", u.SourceAccountNumber, DbType.String, ParameterDirection.Input);
                tempParams.Add("@DestinationAccountNumber", u.DestinationAccountNumber, DbType.String, ParameterDirection.Input);
                tempParams.Add("@DestinationBankCode", u.DestinationBankCode, DbType.String, ParameterDirection.Input);                
                tempParams.Add("@Amount", u.Amount, DbType.Decimal, ParameterDirection.Input);                
                tempParams.Add("@Narration", u.Narration, DbType.String, ParameterDirection.Input);
                tempParams.Add("@ClientReference", u.ClientReference, DbType.String, ParameterDirection.Input);
                tempParams.Add("@TransferStatus", u.TransferStatus, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@TransferType", u.TransferType, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@DateCreated", u.DateCreated, DbType.DateTime2, ParameterDirection.Input);
                tempParams.Add("@ServerReference", u.ServerReference, DbType.String, ParameterDirection.Input);
                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync(
                   @"INSERT INTO Transfers 
                            (UserId,
                            SourceAccountNumber,
                            DestinationAccountNumber,
                            DestinationBankCode,
                            Amount,
                            Narration,
                            ClientReference,
                            TransferStatus,
                            TransferType,
                            DateCreated,
                            ServerReference)
                        VALUES
                            (@UserId,
                             @SourceAccountNumber,
                             @DestinationAccountNumber,
                             @DestinationBankCode,
                             @Amount,
                             @Narration,
                             @ClientReference,
                             @TransferStatus,
                             @TransferType,
                             @DateCreated,
                             @ServerReference);",
                    parameters, token).ConfigureAwait(false);

        }

        public async Task Update(Transfer transfer)
        {

            string query = @"UPDATE Transfers
                             SET TransferStatus = @TransferStatus,
                                 ErrorCode = @ErrorCode
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { transfer.Id, transfer.TransferStatus, transfer.ErrorCode },
                UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task UpdateMany(IEnumerable<Transfer> transfers)
        {
            var parameters = transfers.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@ServerReference", u.ServerReference, DbType.String, ParameterDirection.Input);
                tempParams.Add("@TransferStatus", u.TransferStatus, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@ErrorCode", u.ErrorCode, DbType.String, ParameterDirection.Input);
                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            string sql = @"UPDATE Transfers
                             SET TransferStatus = @TransferStatus,
                                 ErrorCode = @ErrorCode
                                WHERE ServerReference = @ServerReference";
            await _dbConnection.ExecuteAsync(sql, parameters, token).ConfigureAwait(false);
        }
    }
 }
