using Dapper;
using ProjectY.Middleware.Core.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Tests
{
    public interface IDbInitializer
    {
        Task TruncateTables();
    }
    public class DbInitializer : BaseConnection, IDbInitializer
    {
        public DbInitializer(IDbConnection connection) : base(connection)
        {
        }

        public async Task TruncateTables()
        {
            var sql = @"TRUNCATE TABLE Session; 
                        --TRUNCATE TABLE Users";
            //add other tables here
            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
            await _dbConnection.ExecuteAsync(sql);
        }
    }
}
