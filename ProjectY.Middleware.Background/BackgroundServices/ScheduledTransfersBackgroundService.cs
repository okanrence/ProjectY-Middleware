using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background.BackgroundServices
{
    public class ScheduledTransfersBackgroundService : BackgroundService
    {
        private readonly ILogger<ScheduledTransfersBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public ScheduledTransfersBackgroundService(
            ILogger<ScheduledTransfersBackgroundService> logger,
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Scheduled Transfers Background Service is starting.");

            if (!int.TryParse(_configuration["JobsSettings:Transfers:HourlyInterval"], out var hourlyInterval) || hourlyInterval <= 0)
            {
                hourlyInterval = 1; // Default to 1 hour if invalid
                _logger.LogWarning($"Invalid or missing JobsSettings:Transfers:HourlyInterval configuration. Using default: {hourlyInterval} hour(s)");
            }
            var period = TimeSpan.FromHours(hourlyInterval);

            // Run once immediately on startup
            try
            {
                _logger.LogInformation("Executing initial Scheduled Transfers task");
                using (var scope = _serviceProvider.CreateScope())
                {
                    var transferJobs = scope.ServiceProvider.GetRequiredService<ITransferJobs>();
                    await transferJobs.ScheduledTransfers();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during initial Scheduled Transfers task.");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation($"Next Scheduled Transfers run in {period.TotalHours} hours");
                    await Task.Delay(period, stoppingToken);

                    _logger.LogInformation("Executing Scheduled Transfers task");
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var transferJobs = scope.ServiceProvider.GetRequiredService<ITransferJobs>();
                        await transferJobs.ScheduledTransfers();
                    }

                    _logger.LogInformation("Scheduled Transfers task completed.");
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancellation token is triggered
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing Scheduled Transfers task.");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Wait before retrying
                }
            }
        }

        public override Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Scheduled Transfers Background Service is stopping.");
            return base.StopAsync(stoppingToken);
        }
    }
}
