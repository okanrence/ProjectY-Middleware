using Dapper;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class ComplaintDAO : BaseConnection, IComplaintDAO
    {
        public ComplaintDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task<long> Add(Complaint complaint)
        {
            var sql = @"INSERT INTO Complaints
                            (
                                AccountNumber, BankUsed, CardVariant, CategoryName, Channel, ChannelName,  ComplaintOrigin, ComplaintType,
                                CountryId, Currency, CustomerCIF, CustomerName, Description, EChannelMedium, Email, FirstBankBranchCode,
                                FirstBankBranchName, FirstMobileNumber, HasFinancialImplication, Pan, MobileNumber, OtherBankName, PayCategory,
                                PetitionersPrayer, PhoneNumber, PreferredCommChannel, Priority, ReceiversAccountNumber, ReceiversName, RecipientBank, 
                                ReferenceID, RequestedClosureDate, RequestedService, SmartCardNumber, SourceChannel, SourceEmail, SourceMobile, Title, 
                                MultipleTransactions, TransactionAmount, TransactionAmount1, TransactionAmount2, TransactionAmount3, TransactionDate, Type,
                                DateCreated, IsActive
                             )
                             VALUES 
                             (
                                @AccountNumber, @BankUsed, @CardVariant, @CategoryName, @Channel, @ChannelName, @ComplaintOrigin, @ComplaintType, 
                                @CountryId, @Currency, @CustomerCIF, @CustomerName, @Description, @EChannelMedium, @Email, @FirstBankBranchCode,
                                @FirstBankBranchName, @FirstMobileNumber, @HasFinancialImplication, @Pan, @MobileNumber, @OtherBankName, @PayCategory,
                                @PetitionersPrayer, @PhoneNumber, @PreferredCommChannel, @Priority, @ReceiversAccountNumber, @ReceiversName, @RecipientBank,
                                @ReferenceID, @RequestedClosureDate, @RequestedService, @SmartCardNumber, @SourceChannel, @SourceEmail, @SourceMobile, @Title, 
                                @MultipleTransactions, @TransactionAmount, @TransactionAmount1, @TransactionAmount2, @TransactionAmount3, @TransactionDate, @Type,
                                @DateCreated, @IsActive
                            );
                             SELECT SCOPE_IDENTITY()";

            var complaintCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, complaint, UnitOfWorkSession?.GetDbTransaction());
            return complaintCreated;
        }

        public async Task Update(Complaint complaint)
        {
            string query = @"UPDATE Complaints
                             SET TrackingNumber = @TrackingNumber,
                                 StatusDescription = @StatusDescription,
                                 IsActive = @IsActive
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { complaint.Id, complaint.TrackingNumber, complaint.StatusDescription, complaint.IsActive },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
