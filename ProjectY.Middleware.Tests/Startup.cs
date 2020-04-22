using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;

namespace ProjectY.Middleware.Tests
{
    public class Startup
    {
        public IUserDAO UserDAO { get; }
        public IOnboardingDAO OnboardingDAO { get; }
        public IOtpDAO OtpDAO { get; }
        public IOnboardingService OnboardingService { get; }
        public IAuthenticationService AuthenticationService { get; }
        public IOtpService OtpService { get; }

        public Startup()
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            IServiceCollection services = ConfigureServices(config);

            var provider = services.BuildServiceProvider();

            UserDAO = provider.GetRequiredService<IUserDAO>();
            OnboardingDAO = provider.GetRequiredService<IOnboardingDAO>();
            OtpDAO = provider.GetRequiredService<IOtpDAO>();
            OnboardingService = provider.GetRequiredService<IOnboardingService>();
            AuthenticationService = provider.GetRequiredService<IAuthenticationService>();
            OtpService = provider.GetRequiredService<IOtpService>();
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
            services.AddScoped<IOtpService, OtpService>();


            // DAOs
            services.AddScoped<IOnboardingDAO, OnboardingDAO>();
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<IDeviceDAO, DeviceDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();

            //Utilities
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();

            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IBnvServiceProvider, FakeBvnServiceProvider>();
            services.AddScoped<IPostBridgeProvider, FakePostBridgeProvider>();
            services.AddScoped<INotifier, FakeNotifier>();
            services.AddScoped<IWalletServiceProvider, FakeWalletServiceProvider>();
            services.AddScoped<IBankServiceProvider, FakeBankServiceProvider>();

            //concrete
            services.AddScoped<IOtpService, OtpService>();

            var connection = config.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));

            services.Configure<SystemSettings>(opt => config.GetSection("SystemSettings").Bind(opt));

            return services;
        }

        public static Startup Create()
        {
            return new Startup();
        }
    }
}
