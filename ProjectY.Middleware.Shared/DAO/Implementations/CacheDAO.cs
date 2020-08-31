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
using static ProjectY.Middleware.Shared.ApplicationConstants;

namespace ProjectY.Middleware.Shared.DAO
{
    public class CacheDAO : ICacheDAO
    {
        private readonly IConfiguration _configuration;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;

        public CacheDAO(IConfiguration configuration, ICacheOptionsProvider cacheOptionsProvider)
        {
            _configuration = configuration;
            _cacheOptionsProvider = cacheOptionsProvider;
        }

        public async Task DeleteBillPaymentCache()
        {

            var airtimeBillers = _cacheOptionsProvider.GetOptions(DistributedCache.CacheEnum.AirtimeBillers).Identifier;
            var billers = _cacheOptionsProvider.GetOptions(DistributedCache.CacheEnum.Billers).Identifier;
            var categories = _cacheOptionsProvider.GetOptions(DistributedCache.CacheEnum.Categories).Identifier;
            var billerProducts = _cacheOptionsProvider.GetOptions(DistributedCache.CacheEnum.BillerProducts).Identifier;


            using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("CacheConnection"));
            db.Open();
            await db.ExecuteAsync($"Delete from [dbo].[AppCache] where id in ('{airtimeBillers}','{billers}','{categories}') and id like '{billerProducts}%'");
            db.Close();
        }


    }
}   
