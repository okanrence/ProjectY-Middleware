using Dapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<OtpDAO> logger;

        public OtpDAO(IDbConnection connection, ILogger<OtpDAO> logger) : base(connection)
        {
            this.logger = logger;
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
            logger.LogInformation("Connection.State => " + _dbConnection.State.ToString());
            if (_dbConnection.State == ConnectionState.Closed) _dbConnection.Open();
            var query = @"SELECT * FROM OTPs WHERE phonenumber = @phonenumber AND purpose = @purpose and Isactive = 1"; //we are only interested in active OTP
            var result = await _dbConnection.QueryFirstOrDefaultAsync<Otp>(query, new { phonenumber, purpose });
            //_dbConnection.Close();
            return result;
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

