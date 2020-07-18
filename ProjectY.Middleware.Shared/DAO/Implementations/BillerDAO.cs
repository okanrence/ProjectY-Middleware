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
    public class BillerDAO : BaseConnection, IBillerDAO
    {
        public BillerDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task AddMany(IEnumerable<Biller> billers)
        {
            var parameters = billers.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@CategoryId", u.CategoryId, DbType.String, ParameterDirection.Input);
                tempParams.Add("@CurrencyCode", u.CurrencyCode, DbType.String, ParameterDirection.Input);
                tempParams.Add("@CurrencySymbol", u.CurrencySymbol, DbType.String, ParameterDirection.Input);
                tempParams.Add("@CustomerField1", u.CustomerField1, DbType.String, ParameterDirection.Input);
                tempParams.Add("@CustomerField2", u.CustomerField2, DbType.String, ParameterDirection.Input);
                tempParams.Add("@DateCreated", u.DateCreated, DbType.DateTime2, ParameterDirection.Input);
                tempParams.Add("@CustomSectionUrl", u.CustomSectionUrl, DbType.String, ParameterDirection.Input);
                tempParams.Add("@BillerId", u.BillerId, DbType.Int64, ParameterDirection.Input);
                tempParams.Add("@LogoUrl", u.LogoUrl, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Name", u.Name, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Narration", u.Narration, DbType.String, ParameterDirection.Input);
                tempParams.Add("@ShortName", u.ShortName, DbType.String, ParameterDirection.Input);
                tempParams.Add("@SupportEmail", u.SupportEmail, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Surcharge", u.Surcharge, DbType.String, ParameterDirection.Input);
                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync(
                   @"INSERT INTO [dbo].[Billers]
                   ([BillerId]
                   ,[CategoryId]
                   ,[Name]
                   ,[ShortName]
                   ,[Narration]
                   ,[CustomerField1]
                   ,[CustomerField2]
                   ,[LogoUrl]
                   ,[Surcharge]
                   ,[CustomSectionUrl]
                   ,[CurrencyCode]
                   ,[CurrencySymbol]
                   ,[SupportEmail]
                   ,[DateCreated])
             VALUES
                   (@BillerId
                   ,@CategoryId
                   ,@Name
                   ,@ShortName
                   ,@Narration
                   ,@CustomerField1
                   ,@CustomerField2
                   ,@LogoUrl
                   ,@Surcharge
                   ,@CustomSectionUrl
                   ,@CurrencyCode
                   ,@CurrencySymbol
                   ,@SupportEmail
                   ,@DateCreated);",
                    parameters, token).ConfigureAwait(false);
        }

        public async Task<IEnumerable<Biller>> FindByCategory(string categoryId)
        {
            return await _dbConnection.QueryAsync<Biller>("Select * from [dbo].[Billers] where CategoryId = @CategoryId",
                                                                   new Biller { CategoryId = categoryId });
        }

        public async Task Truncate()
        {
            await _dbConnection.ExecuteAsync("Truncate table [dbo].[Billers]");

        }
    }
}
