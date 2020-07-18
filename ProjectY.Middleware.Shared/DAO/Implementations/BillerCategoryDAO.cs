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
    public class BillerCategoryDAO : BaseConnection, IBillerCategoryDAO
    {
        public BillerCategoryDAO(IDbConnection connection) : base(connection)
        {

        }


        public async Task AddMany(IEnumerable<BillerCategory> billerCategories)
        {
            var parameters = billerCategories.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@DateCreated", u.DateCreated, DbType.DateTime2, ParameterDirection.Input);
                tempParams.Add("@BillerCategoryId", u.BillerCategoryId, DbType.Int64, ParameterDirection.Input);
                tempParams.Add("@Name", u.Name, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Description", u.Description, DbType.String, ParameterDirection.Input);

                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync(
                   @"INSERT INTO [dbo].[BillerCategories]
                   ([BillerCategoryId]
                   ,[Name]
                   ,[Description]
                   ,[DateCreated])
             VALUES
                   (@BillerCategoryId
                   ,@Name
                   ,@Description
                   ,@DateCreated);",
                    parameters, token).ConfigureAwait(false);
        }

        public async Task<IEnumerable<BillerCategory>> GetAll()
        {
            return await _dbConnection.QueryAsync<BillerCategory>("Select * from [dbo].[BillerCategories]");
        }

        public async Task Truncate()
        {
            await _dbConnection.ExecuteAsync("Truncate table [dbo].[BillerCategories]");
        }
    }
}
