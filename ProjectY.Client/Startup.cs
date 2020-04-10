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
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.Implementations;
using ProjectY.Middleware.Core.OtpProvider;
using System.Data;
using ProjectY.Middleware.Core.Utilities;
using System.Data.SqlClient;
using ProjectY.Middleware.Client.Filters;
using Microsoft.AspNetCore.Mvc.Filters;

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
            services.AddScoped<IOnboardingService, OnboardingService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<ICustomerService, CustomerService>();

          

            // DAOs
            services.AddScoped<IOnboardingDAO, OnboardingDAO>();
            services.AddScoped<ICustomerDAO, CustomerDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();

            // Utilities
            services.AddScoped<ICodeGenerator, CodeGenerator>();
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();

            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IBnvServiceProvider, FakeBvnServiceProvider>();
            services.AddScoped<IOtpService, FakeOtpService>();
            services.AddScoped<INotifier, FakeNotifier>();

            //Filter
            services.AddScoped<AuthFilter>();

            //concrete
            // services.AddScoped<IOtpService, OtpService>();
            //services.AddScoped<IMessagePackProvider, MessagePackProvider>();
          //  services.AddScoped<IBnvServiceProvider, BvnServiceProvider>();

            var connection = Configuration.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
            services.Configure<SystemSettings>(opt => Configuration.GetSection("SystemSettings").Bind(opt));
            services.Configure<BVNProviderSettings>(opt => Configuration.GetSection("BVNProviderSettings").Bind(opt));

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Project Y APIs", Version = "v1" });
            });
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

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                c.SwaggerEndpoint($"{swaggerJsonBasePath}/swagger/v1/swagger.json", "FBNMobile API");
            });

            app.UseExceptionHandler("/error/500");
        }
    }
}
