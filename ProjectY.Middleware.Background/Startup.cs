using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Hangfire;
using Hangfire.SqlServer;
using Hangfire.Storage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Background.Implementations;
using ProjectY.Middleware.Core.StatementProcessor;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.AccountOpening;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Processors.BillPayments;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Processors.EmailSender;
using ProjectY.Middleware.Processors.Fakes;
using ProjectY.Middleware.Processors.FIP;
using ProjectY.Middleware.Processors.SmsService;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Background
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // Services
            services.AddScoped<ITransferJobs, TransferJobs>();
            services.AddScoped<IBillPaymentJobs, BillPaymentJobs>();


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

            services.AddHangfire(configuration => configuration
              .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
              .UseSimpleAssemblyNameTypeSerializer()
              .UseRecommendedSerializerSettings()
              .UseSqlServerStorage(Configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
              {
                  CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                  SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                  QueuePollInterval = TimeSpan.Zero,
                  UseRecommendedIsolationLevel = true,
                  UsePageLocksOnDequeue = true,
                  DisableGlobalLocks = true
              }));

            services.AddHangfireServer();

            services.AddDistributedSqlServerCache(options =>
            {
                options.ConnectionString =
                   Configuration.GetConnectionString("CacheConnection");
                options.SchemaName = "dbo";
                options.TableName = "AppCache";
            });

            services.AddHttpClient("HttpMessageHandler").ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler()
                {
                    AllowAutoRedirect = false,
                    UseDefaultCredentials = true,
                    ClientCertificateOptions = ClientCertificateOption.Manual,
                    SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls,
                    ServerCertificateCustomValidationCallback = (message, cert, chain, policy) =>
                    {
                        return true;
                    }
                };
            });

            services.AddHttpClient<IBillPaymentsProcessor, BillPaymentsProcessor>().ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler()
                {
                    AllowAutoRedirect = false,
                    UseDefaultCredentials = true,
                    ClientCertificateOptions = ClientCertificateOption.Manual,
                    SslProtocols = System.Security.Authentication.SslProtocols.Tls | System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls12,
                    ServerCertificateCustomValidationCallback = (message, cert, chain, policy) =>
                    {
                        return true;
                    }
                };
            });


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IServiceProvider serviceProvider, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseHangfireDashboard("/dashboard");


            ConfigureJobs(serviceProvider);

        }

        public void ConfigureJobs(IServiceProvider serviceProvider)
        {
            var transferProcessor = serviceProvider.GetRequiredService<ITransferJobs>();
            var billPaymentsProcessor = serviceProvider.GetRequiredService<IBillPaymentJobs>();

            using (var connection = JobStorage.Current.GetConnection())
            {
                foreach (var recurringJob in connection.GetRecurringJobs())
                {
                    RecurringJob.RemoveIfExists(recurringJob.Id);
                }
            }

            var hourlyInternal = Configuration["JobsSettings:Transfers:HourlyInterval"];

            RecurringJob.AddOrUpdate("Refresh Billers", () => billPaymentsProcessor.RefreshBillersCache(), "0 0 5 1/1 * ?");
            RecurringJob.AddOrUpdate("Schduled Transfers", () => transferProcessor.ScheduledTransfers(), $"0 */{hourlyInternal} * * * ");
        } 
    }
}
