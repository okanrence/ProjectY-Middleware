using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class CustomerDAO : ICustomerDAO
    {
        private readonly IDbConnection _connection;

        public CustomerDAO(IDbConnection connection)
        {
            _connection = connection;
        }
        public Task Add(Customer customer)
        {
            var sql = "";
            return _connection.ExecuteAsync(sql, customer);
        }
    }
}
