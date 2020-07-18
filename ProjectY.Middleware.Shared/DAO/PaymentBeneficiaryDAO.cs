using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class PaymentBeneficiaryDAO : BaseConnection, IPaymentBeneficiaryDAO
    {
        public PaymentBeneficiaryDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task Add(PaymentBeneficiary beneficiary)
        {
            string sql = @"INSERT INTO PaymentBeneficiaries (UserId, AccountId, ProductName, ProductCode, BillerId, BillerName, IsActive, DateCreated, Reference) 
                        Values 
                            (@UserId, @AccountId, @ProductName, @ProductCode, @BillerId, @BillerName, @IsActive, @DateCreated, @Reference)";

            await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task Deactivate(PaymentBeneficiary beneficiary)
        {
            string sql = @"UPDATE PaymentBeneficiaries SET
                            DateUpdated = @DateUpdated, 
                            IsActive = @IsActive
                           WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<PaymentBeneficiary> FindByReference(string beneficiaryReference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<PaymentBeneficiary>("Select * from PaymentBeneficiaries where Reference = @Reference",
                                                        new PaymentBeneficiary { Reference = beneficiaryReference });
        }

        public async Task<IEnumerable<PaymentBeneficiary>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<PaymentBeneficiary>("Select * from PaymentBeneficiaries where UserId = @UserId",
                                                                    new PaymentBeneficiary { UserId = userId });
        }
    }
}
