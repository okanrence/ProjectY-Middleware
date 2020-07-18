using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class ReleasedDeviceDAO : BaseConnection, IReleasedDeviceDAO
    {
        public ReleasedDeviceDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(ReleasedDevice releasedDevice)
        {
            string sql = @"INSERT INTO ReleasedDevices (UserId, DeviceId, Model, ReleaseReference, ReleaseStatus, DateCreated) 
                        Values 
                            (@UserId, @DeviceId, @Model, @ReleaseReference, @ReleaseStatus, @DateCreated)";

            await _dbConnection.ExecuteAsync(sql, releasedDevice, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<ReleasedDevice> Find(string releaseReference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<ReleasedDevice>("Select * from ReleasedDevices where ReleaseReference = @ReleaseReference",
                                                                    new ReleasedDevice { ReleaseReference = releaseReference });
        }

        public async Task Update(ReleasedDevice releasedDevice)
        {
            string sql = @"UPDATE ReleasedDevices SET 
                            ReleaseStatus = @ReleaseStatus,
                            DateReleased = @DateReleased
                           WHERE ReleaseReference = @ReleaseReference";
            await _dbConnection.ExecuteAsync(sql, releasedDevice, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
