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
    public class AirtimeBillerDAO : BaseConnection, IAirtimeBillerDAO
    {
        public AirtimeBillerDAO(IDbConnection connection) : base(connection)
        {

        }
      
        public async Task<IEnumerable<Biller>> FindByCategory(string categoryId)
        {
            return await _dbConnection.QueryAsync<Biller>("Select * from [dbo].[Billers] where CategoryId = @CategoryId",
                                                                   new Biller { CategoryId = categoryId });
        }

        public async Task<IEnumerable<AirtimeBiller>> GetAll()
        {
            return await _dbConnection.QueryAsync<AirtimeBiller>("Select * from [dbo].[AirtimeBillers]");
        }

      
    }
}
