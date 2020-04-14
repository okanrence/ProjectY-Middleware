using ProjectY.Middleware.Core.Models;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IUserDAO : IBaseConnection
    { 
        Task<long> Add(User customer);
        Task<User> FindById(long Id); 
        Task<User> FindByEmail(string email); 
        Task<User> FindByPhoneNumber(string phoneNumber);
        Task Update(User customer);
    }
}
