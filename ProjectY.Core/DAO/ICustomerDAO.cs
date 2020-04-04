using ProjectY.Middleware.Core.Models;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ICustomerDAO : IBaseConnection
    { 
        Task<long> Add(Customer customer);
        Task<Customer> FindById(long Id); 
        Task<Customer> FindByEmail(string email); 
        Task<Customer> FindByPhoneNumber(string phoneNumber);
        Task Update(Customer customer);
        Task UpdateLastLogin(Customer customer);
        Task UpdatePin(Customer customer);
    }
}
