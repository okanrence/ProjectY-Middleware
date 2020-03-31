using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class SecretQuestionDAO : BaseConnection, ISecretQuestionDAO
    {

        public SecretQuestionDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task<long> Add(SecretQuestion SecretQuestion)
        {
            string sql = @"INSERT INTO SecretQuestions 
                            (CustomerId,
                            Question,
                            Answer,
                            AnswerSalt,
                            DateCreated) 
                        VALUES 
                            (@CustomerId,
                            @Question,
                            @Answer,
                            @AnswerSalt,
                            @DateCreated);
                            SELECT SCOPE_IDENTITY()";

            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
            var token = base.UnitOfWorkSession.GetDbTransaction();
            return await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, SecretQuestion, token);
        }


        public async Task<SecretQuestion> Find(long Id)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<SecretQuestion>("SELECT * FROM SecretQuestions c WHERE c.Id = @Id",
                                                                    new SecretQuestion { Id = Id });
        }

        public async Task<IEnumerable<SecretQuestion>> FindByCustomerId(long customerId)
        {
            return await _dbConnection.QueryAsync<SecretQuestion>("SELECT * FROM SecretQuestions c WHERE c.CustomerId = @CustomerId",
                                                                   new SecretQuestion { CustomerId = customerId });
        }


        public async Task AddMany(IEnumerable<SecretQuestion> SecretQuestions)
        {

            var parameters = SecretQuestions.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@CustomerId", u.CustomerId, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Question", u.Question, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Answer", u.Answer, DbType.String, ParameterDirection.Input);
                tempParams.Add("@AnswerSalt", u.AnswerSalt, DbType.String, ParameterDirection.Input);
                tempParams.Add("@DateCreated", u.DateCreated, DbType.DateTime2, ParameterDirection.Input);
                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync(
                   @"INSERT INTO SecretQuestions 
                            (CustomerId,
                            Question,
                            Answer,
                            AnswerSalt,
                            DateCreated)
                        VALUES
                            (@CustomerId,
                            @Question,
                            @Answer,
                            @AnswerSalt,
                            @DateCreated);",
                    parameters, token).ConfigureAwait(false);

        }

        public async Task Delete(long customerId)
        {
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync("DELETE FROM SecretQuestions WHERE CustomerId = @CustomerId",
                                                                   new SecretQuestion { CustomerId = customerId }, token);
        }
    }
}

