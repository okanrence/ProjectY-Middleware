using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ProjectY.Middleware.Shared.ApplicationConstants;

namespace ProjectY.Middleware.Background.Implementations
{
    public class BillPaymentJobs : IBillPaymentJobs
    {
        private readonly IBillPaymentsProcessor _billPaymentsProcessor;
        private readonly IBillerRevisionDAO _billerRevisionDAO;
        private readonly ICacheDAO _cacheDAO;
        private readonly ILogger<BillPaymentJobs> _logger;

        public BillPaymentJobs(IBillPaymentsProcessor billPaymentsProcessor, IBillerRevisionDAO billerRevisionDAO, ICacheDAO cacheDAO, ILogger<BillPaymentJobs> logger)
        {
            _billPaymentsProcessor = billPaymentsProcessor;
            _billerRevisionDAO = billerRevisionDAO;
            _cacheDAO = cacheDAO;
            _logger = logger;
        }
        public async Task RefreshBillersCache()
        {
            _logger.LogInformation("Started Refresh Biller Jobs");
            if (await ShouldUpdate())
            {
                await _cacheDAO.Delete(CacheKeys.BILLERS);
                await _cacheDAO.Delete(CacheKeys.CATEGORIES);
            }
        }

        private async Task<bool> ShouldUpdate()
        {
            var shouldUpdate = false;
            var revisionResponse = await _billPaymentsProcessor.GetBillerRevision();
            var currentRevision = revisionResponse.GetPayload();
            var localRevision = await _billerRevisionDAO.GetRecent();
            if (!Equals(currentRevision, localRevision.Revision))
            {
                shouldUpdate = true;
                await _billerRevisionDAO.Add(new BillerRevision { Revision = currentRevision });
            };
            return shouldUpdate;
        }

    }
}
