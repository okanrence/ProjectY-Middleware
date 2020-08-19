using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IScheduledPaymentDAO : IBaseConnection
    {
        Task<long> Add(ScheduledPayment  scheduledPayment);
        Task<IEnumerable<ScheduledPayment>> GetActiveSchedules(long userId, ScheduleType scheduleType);
        Task<ScheduledPayment> Find(long Id);
        Task<ScheduledPayment> FindByReference(string Reference);
        Task Update(ScheduledPayment  scheduledPayment);
        Task<IEnumerable<ScheduledPayment>> GetUserSchedules(long UserId);
        Task<IEnumerable<ScheduledPayment>> GetUserSchedules(long UserId, ScheduleType scheduleType);
    }
}
