using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IReleasedDeviceDAO : IBaseConnection
    {
        Task<ReleasedDevice> Find(string releaseReference);
        Task Add(ReleasedDevice releasedDevice);
        Task Update(ReleasedDevice releasedDevice);
    }
}
