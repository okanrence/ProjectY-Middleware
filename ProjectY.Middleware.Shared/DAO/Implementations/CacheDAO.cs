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
        public CacheDAO(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task DeleteBillPaymentCache()
        {
            using SqlConnection db = new SqlConnection(_configuration.GetConnectionString("CacheConnection"));
            db.Open();
            await db.ExecuteAsync($"Delete from [dbo].[AppCache] where id in ('{CacheKeys.AIRTIME_BILLERS}','{CacheKeys.BILLERS}','{CacheKeys.CATEGORIES}') and id like '{CacheKeys.BILLER_PRODUCTS}%'");
            db.Close();
        }


    }
}   
