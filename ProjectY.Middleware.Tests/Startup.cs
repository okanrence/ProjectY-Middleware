using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared.DAO.Implementations;
using ProjectY.Middleware.Processors.Fakes;
using ProjectY.Middleware.Shared.DistributedCache;

namespace ProjectY.Middleware.Tests
{
    public class Startup
    {
        public IUserDAO UserDAO { get; }
        public IOtpDAO OtpDAO { get; }
        public ISecretQuestionDAO SecretQuestionDAO { get; }
        public IBeneficiaryDAO BeneficiaryDAO { get; }
        public IComplaintDAO ComplaintDAO { get; }
        public IOnboardingService OnboardingService { get; }
        public IAuthenticationService AuthenticationService { get; }
        public IOtpService OtpService { get; }
        public IUserService UserService { get; }
        public ITransferService TransferService { get; }
        public IBeneficiaryService BeneficiaryService { get; }
        public ICryptoProvider CryptoProvider { get; }
        public Startup()
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            IServiceCollection services = ConfigureServices(config);

            var provider = services.BuildServiceProvider();

            UserDAO = provider.GetRequiredService<IUserDAO>();
            OtpDAO = provider.GetRequiredService<IOtpDAO>();
            SecretQuestionDAO = provider.GetRequiredService<ISecretQuestionDAO>();
            BeneficiaryDAO = provider.GetRequiredService<IBeneficiaryDAO>();
            ComplaintDAO = provider.GetRequiredService<IComplaintDAO>();
            OnboardingService = provider.GetRequiredService<IOnboardingService>();
            AuthenticationService = provider.GetRequiredService<IAuthenticationService>();
            OtpService = provider.GetRequiredService<IOtpService>();
            UserService = provider.GetRequiredService<IUserService>();
            TransferService = provider.GetRequiredService<ITransferService>();
            BeneficiaryService = provider.GetRequiredService<IBeneficiaryService>();
            CryptoProvider = provider.GetRequiredService<ICryptoProvider>();

            InitializeData(provider).Wait();

        }

        private static IServiceCollection ConfigureServices(IConfigurationRoot config)
        {
            IServiceCollection services = new ServiceCollection();
            services.AddLogging(logging =>
            {
                logging.AddDebug();
                logging.AddConsole();
            });

            //Services
            services.AddScoped<IOnboardingService, OnboardingService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<ITransferService, TransferService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<IComplaintService, ComplaintService>();

            //DAOs
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<IDeviceDAO, DeviceDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();
            services.AddScoped<IDocumentDAO, DocumentDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<IPaymentDAO, PaymentDAO>();
            services.AddScoped<IBeneficiaryDAO, BeneficiaryDAO>();
            services.AddScoped<IComplaintDAO, ComplaintDAO>();
            //services.AddScoped<IDbInitializer, DbInitializer>();
            services.AddScoped<IJobDAO, JobDAO>();
            services.AddScoped<IUserActivityDAO, UserActivityDAO>();

            //Utilities
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();
            services.AddScoped<IDocumentManager, DocumentManager>();
            services.AddScoped<ICacheProvider, DistributedCacheProvider>();

            //services.AddScoped<ICacheProvider, CacheProvider>();
            services.AddScoped<IMemoryCache, MemoryCache>();

            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IBvnProcessor, FakeBVNServiceProcessor>();
            services.AddScoped<IPostBridgeProcessor, FakePostBridgeProcessor>();
            services.AddScoped<IBankingServicesProcessor, FakeBankingServicesProcessor>();
            services.AddScoped<ICodeGenerator, FakeCodeGenerator>();
            services.AddScoped<IAccountOpeningProcessor, FakeAccountOpeningProcessor>();
            services.AddScoped<IFipProcessor, FakeFipProcessor>();
            services.AddScoped<IComplaintsProcessor, FakeComplaintsProcessor>();

            //Concrete
            services.AddScoped<IOtpService, OtpService>();
            //services.AddScoped<IComplaintsProcessor, ComplaintManagementServiceClient>();
            services.AddScoped<IUserActivityService, UserActivityService>();


            var connection = config.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
            services.Configure<SystemSettings>(opt => config.GetSection("SystemSettings").Bind(opt));
            services.Configure<ComplaintManagementServiceSettings>(opt => config.GetSection("ComplaintManagementServiceSettings").Bind(opt));

            return services;
        }

        public async Task InitializeData(IServiceProvider provider)
        {
            //var dbInitializer = provider.GetRequiredService<IDbInitializer>();
            //await dbInitializer.TruncateTables();
            //var userId = await dbInitializer.SeedUser();
            //await dbInitializer.SeedSecreteQuestion(userId.First());
            //await dbInitializer.SeedDevice(userId.First());
        }
        public static Startup Create()
        {
            return new Startup();
        }
    }
}
