using System;
using ProjectY.Middleware.Shared.Models;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IUserDAO : IBaseConnection
    { 
        Task<long> Add(User user);
        Task<User> Find(long Id); 
        Task<User> FindByEmail(string email); 
        Task<User> FindByPhoneNumber(string phoneNumber);
        Task<User> FindByCustomerId(string customerId);
        Task<User> FindByUsername(string username);
        Task<bool> UsernameIsAvailable(string username);
        Task Update(User user);
        Task<bool> BvnIsRegistered(string bvn);
    }
}
