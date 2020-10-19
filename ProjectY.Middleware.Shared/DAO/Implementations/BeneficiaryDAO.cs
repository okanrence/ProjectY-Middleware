using Dapper;
using Microsoft.Data.SqlClient;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class BeneficiaryDAO : BaseConnection, IBeneficiaryDAO
    {
        public BeneficiaryDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task Add(Beneficiary beneficiary)
        {
            try
            {
                string sql = @"INSERT INTO Beneficiaries (UserId, AccountId, AccountName, BankCode, ProductName, ProductCode, BillerId, BillerName, BeneficiaryType, Email, PhoneNumber, IsActive, DateCreated, Reference) 
                        Values 
                   (@UserId, @AccountId, @AccountName, @BankCode, @ProductName, @ProductCode, @BillerId, @BillerName, @BeneficiaryType, @Email, @PhoneNumber, @IsActive, @DateCreated, @Reference)";

                await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
            }
            catch (SqlException)
            { 
                //do nothing
            }
            
        }

        public async Task Deactivate(Beneficiary beneficiary)
        {
            string sql = @"UPDATE Beneficiaries SET
                           DateUpdated = @DateUpdated, 
                           IsActive = @IsActive
                           WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, beneficiary, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Beneficiary> FindByReference(string beneficiaryReference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Beneficiary>("Select * from Beneficiaries where Reference = @Reference and IsActive = 1",
                                                        new Beneficiary { Reference = beneficiaryReference });
        }

        public async Task<IEnumerable<Beneficiary>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<Beneficiary>("Select * from Beneficiaries where UserId = @UserId and IsActive = 1",
                                                                    new Beneficiary { UserId = userId });
        }
    }
}
