using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class CacheDAO : ICacheDAO
    {
        private readonly IConfiguration _configuration;
        public CacheDAO(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task Delete(string cacheId)
        {
            using SqlConnection db = new SqlConnection(_configuration.GetConnectionString("CacheConnection"));
            db.Open();
            await db.ExecuteAsync($"Delete from [dbo].[AppCache] where id = '{cacheId}'");
            db.Close();
        }


    }
}
