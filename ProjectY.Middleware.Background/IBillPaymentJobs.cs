using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background
{
    public interface IBillPaymentJobs
    {
        Task RefreshBillersCache();

        Task ScheduledAirtimePayments();
        Task ScheduledBillPayments();
    }
}
