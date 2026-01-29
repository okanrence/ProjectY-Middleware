using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectY.Middleware.Client.Filters;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.StatementProcessor;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.AccountOpening;
using ProjectY.Middleware.Processors.AdService;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Processors.BillPayments;
using ProjectY.Middleware.Processors.BVNService;
using ProjectY.Middleware.Processors.CardServices;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Processors.EmailSender;
using ProjectY.Middleware.Processors.Fakes;
using ProjectY.Middleware.Processors.FIP;
using ProjectY.Middleware.Processors.PostBridge;
using ProjectY.Middleware.Processors.SmsService;
using ProjectY.Middleware.Processors.StatementProcessor;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.BackgroundWorker;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DAO.Implementations;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Shared.Fakes;
using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Client
{
    public static class DependencyInstallers
    {
        public static void AddDependencies(this IServiceCollection services, IConfiguration Configuration)
        {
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
            services.AddScoped<INotificationService, NotificationService>();

            // Background Services
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();


            // DAOs
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();
            services.AddScoped<IDeviceDAO, DeviceDAO>();
            services.AddScoped<IDocumentDAO, DocumentDAO>();
            services.AddScoped<IPaymentDAO, PaymentDAO>();
            services.AddScoped<IAccountExclusionDAO, AccountExclusionDAO>();
            services.AddScoped<IBeneficiaryDAO, BeneficiaryDAO>();
            services.AddScoped<IComplaintDAO, ComplaintDAO>();
            services.AddScoped<ITransferDAO, TransferDAO>();
            services.AddScoped<IBillerCategoryDAO, BillerCategoryDAO>();
            services.AddScoped<IBillerDAO, BillerDAO>();
            services.AddScoped<IBillerProductDAO, BillerProductDAO>();
            services.AddScoped<IBillerRevisionDAO, BillerRevisionDAO>();
            services.AddScoped<IPaymentDAO, PaymentDAO>();
            services.AddScoped<IReleasedDeviceDAO, ReleasedDeviceDAO>();
            services.AddScoped<IJobDAO, JobDAO>();
            services.AddScoped<IAirtimeBillerDAO, AirtimeBillerDAO>();
            services.AddScoped<IUserActivityDAO, UserActivityDAO>();
            services.AddScoped<IScheduledPaymentDAO, ScheduledPaymentDAO>();
            services.AddScoped<ICardRequestDAO, CardRequestDAO>();
            services.AddScoped<INotificationContentDAO, NotificationContentDAO>();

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
                 services.AddScoped<IEmailProcessor, EmailSender>();
              //  services.AddSingleton<IEmailProcessor, FakeEmailSender>();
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
                services.AddSingleton<ICacheProvider, FakeDistributedCacheProvider>();
              //  services.AddScoped<ICacheProvider, DistributedCacheProvider>();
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
        }
    }
}
