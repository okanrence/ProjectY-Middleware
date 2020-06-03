using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class FundsTransferDAO : BaseConnection, IFundsTransferDAO
    {
        public FundsTransferDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(FundsTransfer fundsTransfer)
        {
            string query = @" INSERT INTO FundsTransfer
                                 (UserId,
                                  SourceAccountNumber,
                                  DestinationAccountNumber,
                                  Amount,
                                  Narration,
                                  ClientReference,
                                  TransferStatus,
                                  TransferType,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,
                                  @SourceAccountNumber,
                                  @DestinationAccountNumber,
                                  @Amount,
                                  @Narration,
                                  @ClientReference,
                                  @TransferStatus,
                                  @TransferType,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            var transferCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(query, fundsTransfer, UnitOfWorkSession?.GetDbTransaction());
           
            return transferCreated;
        }
        public async Task Update(FundsTransfer fundsTransfer)
        {

            string query = @"UPDATE FundsTransfer
                             SET TransferStatus = @TransferStatus
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { fundsTransfer.Id, fundsTransfer.TransferStatus },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
 }
