using ProjectY.Middleware.Core.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProjectY.Middleware.Tests
{
    public class DBInitializer : BaseConnection
    {
        public DBInitializer(IDbConnection connection) : base(connection)
        {
        }

        public void TruncateTable()
        {
            using (_dbConnection)
            {
                var truncateCommand = _dbConnection.CreateCommand();
                truncateCommand.CommandText = "TRUNCATE TABLE Session; TRUNCATE TABLE Users";
                truncateCommand.ExecuteNonQuery();
            }
        }
    }
}
