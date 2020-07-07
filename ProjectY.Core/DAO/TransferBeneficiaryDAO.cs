using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class TransferBeneficiaryDAO : BaseConnection, ITransferBeneficiaryDAO
    {
        public TransferBeneficiaryDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task Add(TransferBeneficiary beneficiary)
        {
            string sql = @"INSERT INTO TransferBeneficiaries (UserId, AccountId, AccountName, BankCode, IsActive, DateCreated, Reference) 
                        Values 
                            (@UserId, @AccountId, @AccountName, @BankCode, @IsActive, @DateCreated, @Reference)";

            await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task Deactivate(TransferBeneficiary beneficiary)
        {
            string sql = @"UPDATE TransferBeneficiaries SET
                            DateUpdated = @DateUpdated, 
                            IsActive = @IsActive
                           WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<TransferBeneficiary> FindByReference(string beneficiaryReference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<TransferBeneficiary>("Select * from TransferBeneficiaries where Reference = @Reference",
                                                        new TransferBeneficiary { Reference = beneficiaryReference });
        }

        public async Task<IEnumerable<TransferBeneficiary>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<TransferBeneficiary>("Select * from TransferBeneficiaries where UserId = @UserId",
                                                                    new TransferBeneficiary { UserId = userId });
        }
    }
}
