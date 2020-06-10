using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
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
        public async Task Update(Transfer transfer)
        {

            string query = @"UPDATE Transfers
                             SET TransferStatus = @TransferStatus,
                                 ErrorCode = @ErrorCode
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { transfer.Id, transfer.TransferStatus, transfer.ErrorCode },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
 }
