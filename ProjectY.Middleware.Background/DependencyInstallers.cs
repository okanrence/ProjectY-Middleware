using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectY.Middleware.Background.Implementations;
using ProjectY.Middleware.Background.BackgroundServices;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.AccountOpening;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Processors.BillPayments;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Processors.EmailSender;
using ProjectY.Middleware.Processors.Fakes;
using ProjectY.Middleware.Processors.FIP;
using ProjectY.Middleware.Processors.SmsService;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.BackgroundWorker;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background
{
    public static class DependencyInstallers
    {
        public static void AddDependencies(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddScoped<ITransferJobs, TransferJobs>();
            services.AddScoped<IBillPaymentJobs, BillPaymentJobs>();

            // Background Services
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();
            services.AddHostedService<RefreshBillersBackgroundService>();
            services.AddHostedService<ScheduledTransfersBackgroundService>();


            // DAOs
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IPaymentDAO, PaymentDAO>();
            services.AddScoped<IBeneficiaryDAO, BeneficiaryDAO>();
            services.AddScoped<ITransferDAO, TransferDAO>();
            services.AddScoped<IBillerCategoryDAO, BillerCategoryDAO>();
            services.AddScoped<IBillerDAO, BillerDAO>();
            services.AddScoped<IBillerProductDAO, BillerProductDAO>();
            services.AddScoped<IBillerRevisionDAO, BillerRevisionDAO>();
            services.AddScoped<IPaymentDAO, PaymentDAO>();
            services.AddScoped<IReleasedDeviceDAO, ReleasedDeviceDAO>();
            services.AddScoped<IJobDAO, JobDAO>();
            services.AddScoped<IAirtimeBillerDAO, AirtimeBillerDAO>();
            services.AddScoped<ICacheDAO, CacheDAO>();
            services.AddScoped<IScheduledPaymentDAO, ScheduledPaymentDAO>();

            // Utilities
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();
            services.AddScoped<ICacheProvider, DistributedCacheProvider>();
            services.AddSingleton<ICacheOptionsProvider, CacheOptionsProvider>();


            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IPostBridgeProcessor, FakePostBridgeProcessor>();
            services.AddScoped<IBankingServicesProcessor, FakeBankingServicesProcessor>();
            services.AddScoped<ICodeGenerator, FakeCodeGenerator>();
            services.AddScoped<IAccountOpeningProcessor, FakeAccountOpeningProcessor>();
            services.AddScoped<IFipProcessor, FakeFipProcessor>();
            services.AddScoped<ISmsProcessor, FakeSmsSender>();
            //  services.AddScoped<IEmailProcessor, FakeEmailSender>();
            services.AddScoped<IStatementProcessor, FakeStatementProcessor>();
            services.AddScoped<IComplaintsProcessor, FakeComplaintsProcessor>();
            // services.AddScoped<IBillPaymentsProcessor, FakeBillsPaymentProcessor>();

            //Concretes
            //services.AddScoped<IMessagePackProvider, MessagePackProvider>();
            //services.AddScoped<IBankingServicesProcessor, BankingServicesProcessor>();
            //services.AddScoped<ICodeGenerator, CodeGenerator>();
            //services.AddScoped<IFipProcessor, FipServiceProvider>();
            //services.AddScoped<ISmsProcessor, SmsSender>();
            services.AddScoped<IEmailProcessor, EmailSender>();
            //services.AddScoped<IStatementProcessor, StatementProcessor>();
            //services.AddScoped<IComplaintsProcessor, ComplaintManagementServiceClient>();
            services.AddScoped<IBillPaymentsProcessor, BillPaymentsProcessor>();


            var connection = Configuration.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
            services.Configure<SystemSettings>(opt => Configuration.GetSection("SystemSettings").Bind(opt));
            services.Configure<AccountOpeningSettings>(opt => Configuration.GetSection("AccountOpeningSettings").Bind(opt));
            services.Configure<BankingServiceSettings>(opt => Configuration.GetSection("BankServiceSettings").Bind(opt));
            services.Configure<SmsProviderSetting>(opt => Configuration.GetSection("SmsProvider").Bind(opt));
            services.Configure<FipServiceSettings>(opt => Configuration.GetSection("FIPServiceSettings").Bind(opt));
            services.Configure<ComplaintManagementServiceSettings>(opt => Configuration.GetSection("ComplaintManagementSettings").Bind(opt));
            services.Configure<EmailSettings>(opt => Configuration.GetSection("EmailSettings").Bind(opt));
            services.Configure<BillPaymentSettings>(opt => Configuration.GetSection("BillPaymentSettings").Bind(opt));

        }
    }
}
