using Dapper;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public class DeviceDAO : BaseConnection, IDeviceDAO
    {

        public DeviceDAO(IDbConnection connection) : base(connection)
        {
        }

        public async Task Add(Device device)
        {
            string sql = @"INSERT INTO Devices (UserId, DeviceId, Model, IsActive, DateCreated) 
                        Values 
                            (@UserId, @DeviceId, @Model, @IsActive, @DateCreated)";
            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
            await _dbConnection.ExecuteAsync(sql, device, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Device> Find(string deviceId)
        {
            var sql = "Select d.*, c.* from Devices d, User c where d.UserId = c.id and d.DeviceId = @deviceId";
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
                            Model = @Model, 
                            IsActive = @IsActive
                           WHERE ID = @ID";
            await _dbConnection.ExecuteAsync(sql, device, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<Device>> FindByUserId(long userId)
        {
            return await _dbConnection.QueryAsync<Device>("Select * from Devices where UserId = @UserId",
                                                                    new Device { UserId = userId });
        }

        public async Task<bool> IsAvailable(string deviceID)
        {
            var query = "SELECT customer_id FROM Devices WHERE deviceId=@deviceID";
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
