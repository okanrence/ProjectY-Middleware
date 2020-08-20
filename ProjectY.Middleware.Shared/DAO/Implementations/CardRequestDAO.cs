using Dapper;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class CardRequestDAO : BaseConnection, ICardRequestDAO
    {
        public CardRequestDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task<long> Add(Models.CardRequest cardRequest)
        {
            var sql = @"INSERT INTO CardRequests
                            (
                                UserId, 
                                AccountNumber,
                                BranchCode,
                                CardType,
                                ConfirmationNumber,
                                RequestStatus,
                                ErrorMesssage,
                                DateCreated
                             )
                             VALUES 
                             ( @UserId, 
                                @AccountNumber,
                                @BranchCode,
                                @CardType,
                                @ConfirmationNumber,
                                @RequestStatus,
                                @ErrorMesssage,
                                @DateCreated
                            );
                             SELECT SCOPE_IDENTITY()";

           return await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, cardRequest, UnitOfWorkSession?.GetDbTransaction());
        }

       


        public async Task Update(Models.CardRequest cardRequest)
        {

            string query = @"UPDATE CardRequests
                             SET ConfirmationNumber = @ConfirmationNumber,
                                 Status = @Status,
                                 ErrorMesssage = @ErrorMesssage
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query,
                                            new Models.CardRequest
                                            {
                                                Id = cardRequest.Id,
                                                ConfirmationNumber = cardRequest.ConfirmationNumber,
                                                ErrorMessage  =  cardRequest.ErrorMessage, 
                                                RequestStatus = cardRequest.RequestStatus 
                                            },
                UnitOfWorkSession?.GetDbTransaction());
        }

       public async Task<IEnumerable<Models.CardRequest>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<Models.CardRequest>(@"Select * from CardRequests where UserId = @UserId",
                                                                    new Models.CardRequest { UserId = userId });
        }

        public async Task<Models.CardRequest> Find(long id)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Models.CardRequest>(@"Select * from CardRequests where Id = @id",
                                                                    new Models.CardRequest {  Id = id });
        }
    }
}
