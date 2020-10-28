using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProjectY.Middleware.Processors.BVNService;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.OtpProvider;
using System.Data;
using System.Data.SqlClient;
using ProjectY.Middleware.Client.Filters;
using System.Reflection;
using System.IO;
using ProjectY.Middleware.Processors.PostBridge;
using System.Net.Http;
using ProjectY.Middleware.Processors.SmsService;
using Newtonsoft.Json.Converters;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Processors.BillPayments;
using System.Net;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Processors.FIP;
using ProjectY.Middleware.Processors.EmailSender;
using Hangfire;
using Hangfire.SqlServer;
using ProjectY.Middleware.Shared.DAO.Implementations;
using ProjectY.Middleware.Processors.Fakes;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Processors.AdService;
using ProjectY.Middleware.Processors.AccountOpening;
using System.Text.Json.Serialization;
using ProjectY.Middleware.Processors.CardServices;
using ProjectY.Middleware.Core.StatementProcessor;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Processors.StatementProcessor;
using ProjectY.Middleware.Shared.Fakes;

namespace ProjectY.Client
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

            services.AddMvc().AddJsonOptions(opt =>
             {
                 opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                 opt.JsonSerializerOptions.IgnoreNullValues = true;
             });

            services.AddScoped<IOnboardingService, OnboardingService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITransferService, TransferService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<IComplaintService, ComplaintService>();
            services.AddScoped<IBillPaymentService, BillPaymentServices>();
            services.AddScoped<IUserActivityService, UserActivityService>();
            services.AddScoped<ICardService, CardsService>();
            services.AddScoped<IBankUtilityService, BankUtilityService>();


            // DAOs
            services.AddTransient<IUserDAO, UserDAO>();
            services.AddTransient<IOtpDAO, OtpDAO>();
            services.AddTransient<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddTransient<ISessionDAO, SessionDAO>();
            services.AddTransient<IDeviceDAO, DeviceDAO>();
            services.AddTransient<IDocumentDAO, DocumentDAO>();
            services.AddTransient<IPaymentDAO, PaymentDAO>();
            services.AddTransient<IAccountExclusionDAO, AccountExclusionDAO>();
            services.AddTransient<IBeneficiaryDAO, BeneficiaryDAO>();
            services.AddTransient<IComplaintDAO, ComplaintDAO>();
            services.AddTransient<ITransferDAO, TransferDAO>();
            services.AddTransient<IBillerCategoryDAO, BillerCategoryDAO>();
            services.AddTransient<IBillerDAO, BillerDAO>();
            services.AddTransient<IBillerProductDAO, BillerProductDAO>();
            services.AddTransient<IBillerRevisionDAO, BillerRevisionDAO>();
            services.AddTransient<IPaymentDAO, PaymentDAO>();
            services.AddTransient<IReleasedDeviceDAO, ReleasedDeviceDAO>();
            services.AddTransient<IJobDAO, JobDAO>();
            services.AddTransient<IAirtimeBillerDAO, AirtimeBillerDAO>();
            services.AddTransient<IUserActivityDAO, UserActivityDAO>();
            services.AddTransient<IScheduledPaymentDAO, ScheduledPaymentDAO>();
            services.AddTransient<ICardRequestDAO, CardRequestDAO>();
            services.AddTransient<INotificationContentDAO, NotificationContentDAO>();

            // Utilities
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IDocumentManager, DocumentManager>();
            //services.AddScoped(typeof(ICacheProvider<>), typeof(DistibutedCacheProvider<>));
            services.AddSingleton<ICacheOptionsProvider, CacheOptionsProvider>();

            services.AddScoped<INotificationService, NotificationService>();
            services.AddSingleton<ITemplateProvider, TemplateProvider>();

            //Filters
            services.AddScoped<AuthFilter>();
            services.AddScoped<UserActivityFilter>();

            var useMocks = Configuration.GetValue<bool>("SystemSettings:UseMocks");

            if (useMocks)
            {
                //Fakes

                services.AddSingleton<IMessagePackProvider, FakeMessagePackProvider>();
                services.AddSingleton<IPostBridgeProcessor, FakePostBridgeProcessor>();
                services.AddSingleton<IBvnProcessor, FakeBVNServiceProcessor>();
                services.AddSingleton<IBankingServicesProcessor, FakeBankingServicesProcessor>();
                services.AddSingleton<ICodeGenerator, FakeCodeGenerator>();
                services.AddSingleton<IAccountOpeningProcessor, FakeAccountOpeningProcessor>();
                services.AddSingleton<IFipProcessor, FakeFipProcessor>();
                services.AddSingleton<ISmsProcessor, FakeSmsSender>();
               // services.AddScoped<IEmailProcessor, EmailSender>();
                services.AddSingleton<IEmailProcessor, FakeEmailSender>();
                services.AddSingleton<IStatementProcessor, FakeStatementProcessor>();
                services.AddSingleton<IComplaintsProcessor, FakeComplaintsProcessor>();
                services.AddSingleton<IBillPaymentsProcessor, FakeBillsPaymentProcessor>();
                services.AddSingleton<IAdService, FakeAdProcessor>();
                services.AddSingleton<ICardRequestProcessor, FakeCardRequestProcessor>();
                services.AddSingleton<ICacheProvider, FakeDistributedCacheProvider>();

            }
            else
            {
                //Concretes
                // services.AddScoped<IMessagePackProvider, MessagePackProvider>();
                services.AddSingleton<IMessagePackProvider, FakeMessagePackProvider>();

                services.AddScoped<IPostBridgeProcessor, PostBridgeProcessor>();
                services.AddScoped<IBvnProcessor, BvnProcessor>();
                services.AddScoped<IBankingServicesProcessor, BankingServicesProcessor>();

                // services.AddScoped<ICodeGenerator, CodeGenerator>();
                services.AddSingleton<ICodeGenerator, FakeCodeGenerator>();

                services.AddScoped<IAccountOpeningProcessor, AccountOpeningProvider>();
                services.AddScoped<IFipProcessor, FipServiceProvider>();


                //services.AddScoped<ISmsProcessor, SmsSender>();
                services.AddSingleton<ISmsProcessor, FakeSmsSender>();

                 services.AddScoped<IEmailProcessor, EmailSender>();

                services.AddScoped<IStatementProcessor, StatementProcessor>();
                services.AddScoped<IComplaintsProcessor, ComplaintManagementServiceClient>();
                services.AddScoped<IBillPaymentsProcessor, BillPaymentsProcessor>();
                services.AddScoped<IAdService, AdServiceClient>();
                services.AddScoped<ICardRequestProcessor, CardServiceProcessor>();
                services.AddScoped<ICacheProvider, DistributedCacheProvider>();

            }


            var connection = Configuration.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));

            services.Configure<SystemSettings>(opt => Configuration.GetSection("SystemSettings").Bind(opt));
            services.Configure<BVNProviderSettings>(opt => Configuration.GetSection("BVNProviderSettings").Bind(opt));
            services.Configure<PostBridgeSettings>(opt => Configuration.GetSection("PostBridgeSettings").Bind(opt));
            services.Configure<BankingServiceSettings>(opt => Configuration.GetSection("BankingServiceSettings").Bind(opt));
            services.Configure<SmsProviderSetting>(opt => Configuration.GetSection("SmsProvider").Bind(opt));
            services.Configure<FipServiceSettings>(opt => Configuration.GetSection("FIPServiceSettings").Bind(opt));
            services.Configure<ComplaintManagementServiceSettings>(opt => Configuration.GetSection("ComplaintManagementSettings").Bind(opt));
            services.Configure<EmailSettings>(opt => Configuration.GetSection("EmailSettings").Bind(opt));
            services.Configure<BillPaymentSettings>(opt => Configuration.GetSection("BillPaymentSettings").Bind(opt));
            services.Configure<AdSettings>(opt => Configuration.GetSection("AdSettings").Bind(opt));
            services.Configure<AccountOpeningSettings>(opt => Configuration.GetSection("AccountOpeningSettings").Bind(opt));
            services.Configure<CardServiceSettings>(opt => Configuration.GetSection("CardServiceSettings").Bind(opt));
            services.Configure<StatementServiceSettings>(opt => Configuration.GetSection("StatementServiceSettings").Bind(opt));
            services.Configure<TemplateSettings>(opt => Configuration.GetSection("TemplateSettings").Bind(opt));

            //services.AddMemoryCache();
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

            services.AddHangfire(configuration => configuration
             .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
             .UseSimpleAssemblyNameTypeSerializer()
             .UseRecommendedSerializerSettings()
             .UseSqlServerStorage(Configuration.GetConnectionString("ApplicationConnection"), new SqlServerStorageOptions
             {
                 CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                 SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                 QueuePollInterval = TimeSpan.Zero,
                 UseRecommendedIsolationLevel = true,
                 UsePageLocksOnDequeue = true,
                 DisableGlobalLocks = true
             }));

            services.AddHangfireServer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Project Y APIs", Version = "v1" });
                // XML Documentation
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);

                c.OperationFilter<SwaggerHeaderFilter>();
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/error/500");
            }

            //app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                c.SwaggerEndpoint($"{swaggerJsonBasePath}/swagger/v1/swagger.json", "Project Y APIs");
            });

            app.UseHangfireDashboard("/BackgroundWorker");

        }


    }
}
