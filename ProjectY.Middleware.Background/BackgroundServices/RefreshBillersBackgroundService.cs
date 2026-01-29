using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background.BackgroundServices
{
    public class RefreshBillersBackgroundService : BackgroundService
    {
        private readonly ILogger<RefreshBillersBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _period = TimeSpan.FromDays(1); // Run daily at 5 AM

        public RefreshBillersBackgroundService(
            ILogger<RefreshBillersBackgroundService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Refresh Billers Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Calculate delay until 5 AM
                    var now = DateTime.Now;
                    var nextRun = new DateTime(now.Year, now.Month, now.Day, 5, 0, 0);
                    if (now > nextRun)
                    {
                        nextRun = nextRun.AddDays(1);
                    }
                    var delay = nextRun - now;

                    _logger.LogInformation($"Next Refresh Billers run scheduled at {nextRun}");
                    await Task.Delay(delay, stoppingToken);

                    _logger.LogInformation("Executing Refresh Billers task");
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var billPaymentJobs = scope.ServiceProvider.GetRequiredService<IBillPaymentJobs>();
                        await billPaymentJobs.RefreshBillersCache();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing Refresh Billers task.");
                }
            }
        }

        public override Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Refresh Billers Background Service is stopping.");
            return base.StopAsync(stoppingToken);
        }
    }
}
