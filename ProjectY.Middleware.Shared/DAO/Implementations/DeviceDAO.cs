using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class DeviceDAO : BaseConnection, IDeviceDAO
    {

        public DeviceDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task Add(Device device)
        {
            string sql = @"INSERT INTO Devices (UserId, DeviceId, Model, DateCreated) 
                        Values 
                            (@UserId, @DeviceId, @Model, @DateCreated)";
         
            await _dbConnection.ExecuteAsync(sql, device, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Device> Find(string deviceId)
        {
            var sql = "Select d.*, c.* from Devices d, Users c where d.UserId = c.id and d.DeviceId = @deviceId";
            return (await _dbConnection.QueryAsync<Device, User, Device>(sql,
                (d, c) =>
                {
                    d.User = c;
                    return d;
                }, new { DeviceId = deviceId },
                splitOn: "ID"
                )).FirstOrDefault();
        }

        public async Task Update(Device device)
        {
            string sql = @"UPDATE Devices SET 
                            UserId = @UserId,
                            Model = @Model
                           WHERE ID = @ID";
            await _dbConnection.ExecuteAsync(sql, device, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<Device>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<Device>("Select * from Devices where UserId = @UserId",
                                                                    new Device { UserId = userId });
        }

        public async Task Delete(string deviceId)
        {
            var sql = "Delete from Devices where DeviceId = @DeviceId";
            await _dbConnection.ExecuteAsync(sql, new Device { DeviceId = deviceId}, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<bool> IsAvailable(string deviceID)
        {
            var query = "SELECT userId FROM Devices WHERE deviceId=@deviceID";
            var result = await _dbConnection.ExecuteScalarAsync<long?>(query, new { deviceID });
            return result == null;
        }

        public async Task<int> CountAssignedDevices(long userId)
        {
            var query = "SELECT COUNT(id) FROM Devices WHERE UserId = @userId";
            return await _dbConnection.ExecuteScalarAsync<int>(query, new { userId });
        }
    }
}
