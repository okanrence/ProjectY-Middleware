using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IDeviceDAO : IBaseConnection
    {
        Task<Device> Find(string deviceKey);
        Task Add(Device device);
        Task Update(Device device);
        Task<IEnumerable<Device>> FindByUserId(long userId);
        Task<bool> IsAvailable(string deviceID);
        Task<int> CountAssignedDevices(long userId);
        Task Delete(string deviceId);
    }
}
