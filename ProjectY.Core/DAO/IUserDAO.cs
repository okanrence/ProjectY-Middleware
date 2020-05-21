using System;
using ProjectY.Middleware.Core.Models;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IUserDAO : IBaseConnection
    { 
        Task<long> Add(User user);
        Task<User> FindById(long Id); 
        Task<User> FindByEmail(string email); 
        Task<User> FindByPhoneNumber(string phoneNumber);
        Task<User> FindByUsername(string username);
        Task<bool> UsernameIsAvailable(string username);
        Task Update(User user);
        Task<bool> BvnIsRegistered(string bvn);
    }
}
