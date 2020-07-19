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
    public class ComplaintDAO : BaseConnection, IComplaintDAO
    {
        public ComplaintDAO(IDbConnection connection) : base(connection)
        {

        }
        public async Task<long> Add(Complaint complaint)
        {
            var sql = @"INSERT INTO Complaints
                            (
                                UserId, AccountNumber, BankUsed, CardVariant, CategoryName, Channel, ChannelName,  ComplaintOrigin, ComplaintType,
                                CountryId, Currency, CustomerCIF, CustomerName, Description, EChannelMedium, Email, FirstBankBranchCode,
                                FirstBankBranchName, FirstMobileNumber, HasFinancialImplication, Pan, MobileNumber, OtherBankName, PayCategory,
                                PetitionersPrayer, PhoneNumber, PreferredCommChannel, Priority, ReceiversAccountNumber, ReceiversName, RecipientBank, 
                                ReferenceID, RequestedClosureDate, RequestedService, SmartCardNumber, SourceChannel, SourceEmail, SourceMobile, Title, 
                                MultipleTransactions, TransactionAmount, TransactionAmount1, TransactionAmount2, TransactionAmount3, TransactionDate, Type,
                                DateCreated, CreationStatus
                             )
                             VALUES 
                             (
                                @UserId, @AccountNumber, @BankUsed, @CardVariant, @CategoryName, @Channel, @ChannelName, @ComplaintOrigin, @ComplaintType, 
                                @CountryId, @Currency, @CustomerCIF, @CustomerName, @Description, @EChannelMedium, @Email, @FirstBankBranchCode,
                                @FirstBankBranchName, @FirstMobileNumber, @HasFinancialImplication, @Pan, @MobileNumber, @OtherBankName, @PayCategory,
                                @PetitionersPrayer, @PhoneNumber, @PreferredCommChannel, @Priority, @ReceiversAccountNumber, @ReceiversName, @RecipientBank,
                                @ReferenceID, @RequestedClosureDate, @RequestedService, @SmartCardNumber, @SourceChannel, @SourceEmail, @SourceMobile, @Title, 
                                @MultipleTransactions, @TransactionAmount, @TransactionAmount1, @TransactionAmount2, @TransactionAmount3, @TransactionDate, @Type,
                                @DateCreated, @CreationStatus
                            );
                             SELECT SCOPE_IDENTITY()";

            var complaintCreated = await _dbConnection.QueryFirstOrDefaultAsync<long>(sql, complaint, UnitOfWorkSession?.GetDbTransaction());
            return complaintCreated;
        }

        public async Task<Complaint> Find(Complaint complaint)
        {
            var query = @"SELECT * FROM Complaints WHERE TrackingNumber = @TrackingNumber AND UserId = @UserId";
            return await _dbConnection.QueryFirstOrDefaultAsync<Complaint>(query, new { complaint.UserId, complaint.TrackingNumber });
        }

        public async Task Update(Complaint complaint)
        {
            string query = @"UPDATE Complaints
                             SET TrackingNumber = @TrackingNumber,
                                 RealTimeStatus = @RealTimeStatus,
                                 RealTimeStatusReason = @RealTimeStatusReason,
                                 StatusDescription = @StatusDescription,
                                 CreationStatus = @CreationStatus
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, 
                                            new { complaint.Id, complaint.TrackingNumber, complaint.StatusDescription, 
                                                  complaint.CreationStatus, complaint.RealTimeStatus, complaint.RealTimeStatusReason },
                UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<Complaint>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<Complaint>(@"Select * from Complaints where UserId = @UserId",
                                                                    new Complaint { UserId = userId });
        }

        public async Task<IEnumerable<Complaint>> FindByDateRange(DateRangeDTO dateRange, long userId)
        {

            var sql = @"Select * from Complaints where DateCreated between @StartDate and @EndDate and UserId = @userId";
            return await _dbConnection.QueryAsync<Complaint>(sql, new { userId, dateRange.StartDate, dateRange.EndDate });
        }
    }
}
