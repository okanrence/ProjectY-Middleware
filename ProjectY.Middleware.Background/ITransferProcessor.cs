using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background
{
    public interface ITransferProcessor
    {
      //  [AutomaticRetry(Attempts = 0)]
        Task ScheduledTransfers();
    }
}
