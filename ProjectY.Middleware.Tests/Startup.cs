using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.DAO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProjectY.Middleware.Tests
{
   public class Startup
    {
        public ICustomerDAO CustomerDAO { get; }

        public Startup()
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
            IServiceCollection services = new ServiceCollection();
            services.AddLogging(logging =>
            {
                logging.AddDebug();
                logging.AddConsole();
            });

            services.AddScoped<ICustomerDAO, CustomerDAO>();

            var provider = services.BuildServiceProvider();
            CustomerDAO = provider.GetRequiredService<ICustomerDAO>();

        }

        public static Startup Create()
        {
            return new Startup();
        }
    }
}
