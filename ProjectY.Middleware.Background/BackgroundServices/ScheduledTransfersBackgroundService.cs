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

            var hourlyInterval = int.Parse(_configuration["JobsSettings:Transfers:HourlyInterval"] ?? "1");
            var period = TimeSpan.FromHours(hourlyInterval);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Executing Scheduled Transfers task");
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var transferJobs = scope.ServiceProvider.GetRequiredService<ITransferJobs>();
                        await transferJobs.ScheduledTransfers();
                    }

                    _logger.LogInformation($"Scheduled Transfers task completed. Next run in {period.TotalHours} hours");
                    await Task.Delay(period, stoppingToken);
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
