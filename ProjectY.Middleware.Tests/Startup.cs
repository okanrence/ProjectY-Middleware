using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Tests
{
    public class Startup
    {
        public IUserDAO UserDAO { get; }
        public IOtpDAO OtpDAO { get; }
        public ISecretQuestionDAO SecretQuestionDAO { get; }
        public IOnboardingService OnboardingService { get; }
        public IAuthenticationService AuthenticationService { get; }
        public IOtpService OtpService { get; }
        public IUserService UserService { get; }
        public ITransferService TransferService { get; }
        public ICryptoProvider CryptoProvider { get; set; }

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
            OnboardingService = provider.GetRequiredService<IOnboardingService>();
            AuthenticationService = provider.GetRequiredService<IAuthenticationService>();
            OtpService = provider.GetRequiredService<IOtpService>();
            UserService = provider.GetRequiredService<IUserService>();
            TransferService = provider.GetRequiredService<ITransferService>();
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

            //DAOs
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<IDeviceDAO, DeviceDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();
            services.AddScoped<IDocumentDAO, DocumentDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ITransferDAO, TransferDAO>();
            services.AddScoped<IDbInitializer, DbInitializer>();

            //Utilities
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();
            services.AddScoped<IDocumentManager, DocumentManager>();

            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IBvnServiceProvider, FakeBvnServiceProvider>();
            services.AddScoped<IPostBridgeProvider, FakePostBridgeProvider>();
            services.AddScoped<INotifier, FakeNotifier>();
            services.AddScoped<IBankServiceProvider, FakeBankServiceProvider>();
            services.AddScoped<ICodeGenerator, FakeCodeGenerator>();
            services.AddScoped<IAccountOpeningProvider, FakeAccountOpeningProvider>();

            //Concrete
            services.AddScoped<IOtpService, OtpService>();

            var connection = config.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
            services.Configure<SystemSettings>(opt => config.GetSection("SystemSettings").Bind(opt));

            return services;
        }

        public async Task InitializeData(IServiceProvider provider)
        {
            var dbInitializer = provider.GetRequiredService<IDbInitializer>();
            await dbInitializer.TruncateTables();
            var userId = await dbInitializer.SeedUser();
            await dbInitializer.SeedSecreteQuestion(userId.First());
            await dbInitializer.SeedDevice(userId.First());
        }
        public static Startup Create()
        {
            return new Startup();
        }
    }
}
