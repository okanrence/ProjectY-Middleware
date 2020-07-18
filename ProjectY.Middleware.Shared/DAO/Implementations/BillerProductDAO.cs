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
    public class BillerProductDAO : BaseConnection, IBillerProductDAO
    {
        public BillerProductDAO(IDbConnection connection) : base(connection)
        {

        }

     
        public async Task AddMany(IEnumerable<BillerProduct> billerProducts)
        {
            var parameters = billerProducts.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@DateCreated", u.DateCreated, DbType.DateTime2, ParameterDirection.Input);
                tempParams.Add("@BillerProductId", u.BillerProductId, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Name", u.Name, DbType.String, ParameterDirection.Input);
                tempParams.Add("@BillerName", u.BillerName, DbType.String, ParameterDirection.Input);
                tempParams.Add("@ConsumerIdField", u.ConsumerIdField, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Code", u.Code, DbType.String, ParameterDirection.Input);
                tempParams.Add("@BillerType", u.BillerType, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@ItemFee", u.ItemFee, DbType.Decimal, ParameterDirection.Input);
                tempParams.Add("@Amount", u.Amount, DbType.Decimal, ParameterDirection.Input);
                tempParams.Add("@BillerCategoryId", u.BillerCategoryId, DbType.String, ParameterDirection.Input);
                tempParams.Add("@CurrencyCode", u.CurrencyCode, DbType.String, ParameterDirection.Input);
                tempParams.Add("@IsAmountFixed", u.IsAmountFixed, DbType.Boolean, ParameterDirection.Input);
                tempParams.Add("@PaymentCode", u.PaymentCode, DbType.String, ParameterDirection.Input);
                tempParams.Add("@AmountType", u.AmountType, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@BillerId", u.AmountType, DbType.String, ParameterDirection.Input);

                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            await _dbConnection.ExecuteAsync(
                   @"INSERT INTO [dbo].[BillerProducts]
                   ([BillerProductId]
                   ,[Name]
                   ,[BillerName]
                   ,[ConsumerIdField]
                   ,[Code]
                   ,[BillerType]
                   ,[ItemFee]
                   ,[Amount]
                   ,[BillerId]
                   ,[BillerCategoryId]
                   ,[CurrencyCode]
                   ,[IsAmountFixed]
                   ,[PaymentCode]
                   ,[AmountType]
                   ,[DateCreated])
             VALUES
                   (@BillerProductId
                   ,@Name
                   ,@BillerName
                   ,@ConsumerIdField
                   ,@Code
                   ,@BillerType
                   ,@ItemFee
                   ,@Amount
                   ,@BillerId
                   ,@BillerCategoryId
                   ,@CurrencyCode
                   ,@IsAmountFixed
                   ,@PaymentCode
                   ,@AmountType
                   ,@DateCreated);",
                    parameters, token).ConfigureAwait(false);
        }

    

        public async Task<IEnumerable<BillerProduct>> FindByBiller(string billerId)
        {
            return await _dbConnection.QueryAsync<BillerProduct>("Select * from [dbo].[BillerProducts] where BillerId = @BillerId",
                                                                   new BillerProduct {   BillerId = billerId });
        }

        public async Task Truncate()
        {
            await _dbConnection.ExecuteAsync("Truncate table [dbo].[BillerProducts]");
        }
    }
}
