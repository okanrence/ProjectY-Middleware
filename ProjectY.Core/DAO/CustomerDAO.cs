// using Dapper;
// using ProjectY.Middleware.Core.Models;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.Text;
// using System.Threading.Tasks;

// namespace ProjectY.Middleware.Core.DAO
// {
//     public class CustomerDAO : ICustomerDAO
//     {
//         private readonly IDbConnection _connection;

//         public CustomerDAO(IDbConnection connection)
//         {
//             _connection = connection;
//         }
//         public async Task<ServiceResponse<int>> Add(Customer customer)
//         {
//             ServiceResponse<int> response = new ServiceResponse<int>();
//             var sql = "";
//             var user = await _connection.ExecuteAsync(sql, customer);
//             response.Data = user;
//             return response;
//         }
//     }
// }
