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
    public class BillerRevisionDAO : BaseConnection, IBillerRevisionDAO
    {
        public BillerRevisionDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(BillerRevision revision)
        {
            string query = @"INSERT INTO BillerRevisions
                            ( Revision, DateCreated )
                            VALUES
                             ( @Revision, @DateCreated );";

            await _dbConnection.ExecuteAsync(query, revision, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<BillerRevision> GetRecent()
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<BillerRevision>("Select Top 1 (*) from [dbo].[BillersRevisions] order by DateCreated desc");
        }
    }



}
