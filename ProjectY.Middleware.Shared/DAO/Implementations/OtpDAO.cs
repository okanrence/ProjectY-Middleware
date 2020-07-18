using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class OtpDAO : BaseConnection, IOtpDAO
    {

        public OtpDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task Add(Otp otp)
        {
           
                string query = @" INSERT INTO OTPs
                                 (phonenumber,
                                  salt,
                                  code,
                                  isactive,
                                  datecreated,
                                  purpose)
                                VALUES
                                ( 
                                  @PhoneNumber,
                                  @Salt,
                                  @Code,
                                  @isactive,
                                  @DateCreated,
                                  @Purpose
                                )";

                await _dbConnection.ExecuteAsync(query, otp, UnitOfWorkSession?.GetDbTransaction());
           
        }

       

        public async Task Deactivate(string phonenumber, OtpPurpose purpose)
        {
            string query = @"UPDATE OTPs 
                             SET isactive = 0 
                             WHERE phonenumber = @phonenumber AND purpose = @purpose";
            await _dbConnection.ExecuteAsync(query, new { phonenumber, purpose }, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Otp> Find(string phonenumber, OtpPurpose purpose)
        {
            var query = @"SELECT * FROM OTPs WHERE phonenumber = @phonenumber AND purpose = @purpose and Isactive = 1"; //we are only interested in active OTP
            return await _dbConnection.QueryFirstOrDefaultAsync<Otp>(query, new { phonenumber, purpose });
        }

        public async Task Update(Otp otp)
        {
            string query = @"UPDATE OTPs
                             SET code = @Code,
                                 salt = @Salt,
                                 datecreated = @DateCreated,
                                 isactive = @isactive
                                WHERE id = @Id";
            await _dbConnection.ExecuteAsync(query, new { otp.Code, otp.Salt, otp.Id, otp.DateCreated, otp.IsActive },
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}

