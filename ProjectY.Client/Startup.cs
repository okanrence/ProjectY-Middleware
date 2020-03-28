using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.Fakes;
using ProjectY.Middleware.Core.Providers;
using Services_BVN;
using static Services_BVN.ServiceClient;
using System.ServiceModel;
using ProjectY.Core.BVNService;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.OtpProvider;
using System.Data;
using System.Data.SqlClient;
using ProjectY.Middleware.Core.Utilities;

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
            services.AddScoped<IBVNServiceProvider, BvnServiceProvider>();
            // services.AddScoped<ICustomerDAO, CustomerDAO>();
            services.AddScoped<IOnboardingService, OnboardingService>();
            services.AddSingleton<IOmniChannelProvider, FakeOmniChannelProvider>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<IOtpService, OtpService>();

            // Utilities
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IMessagePackProvider, MessagePackProvider>();

            var connection = Configuration.GetConnectionString("");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //app.Run(async (context) => {
            //    var client = new ServiceClient();
            //    var response = await client.BVNEnquiryAsync("2345566777");
            //});
        }
    }
}
