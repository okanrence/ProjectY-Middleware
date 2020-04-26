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
using System.Reflection;
using System.IO;
using ProjectY.Middleware.Core.PostBridge;
using System.Net.Http;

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
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountLinkingService, AccountLinkingService>();



            // DAOs
            services.AddScoped<IOnboardingDAO, OnboardingDAO>();
            services.AddScoped<IUserDAO, UserDAO>();
            services.AddScoped<IOtpDAO, OtpDAO>();
            services.AddScoped<ISecretQuestionDAO, SecretQuestionDAO>();
            services.AddScoped<ISessionDAO, SessionDAO>();
            services.AddScoped<IDeviceDAO, DeviceDAO>();
            services.AddScoped<IAccountLinkingDAO, AccountLinkingDAO>();

            // Utilities
            services.AddScoped<ICryptoProvider, CryptoProvider>();
            services.AddScoped<IMessageProvider, MessageProvider>();
            services.AddScoped<IValidators, Validators>();

            //Fakes
            services.AddScoped<IMessagePackProvider, FakeMessagePackProvider>();
            services.AddScoped<IPostBridgeProvider, FakePostBridgeProvider>();
           //services.AddScoped<IOtpService, FakeOtpService>();
            services.AddScoped<INotifier, FakeNotifier>();
            services.AddScoped<IWalletServiceProvider, FakeWalletServiceProvider>();
            services.AddScoped<IBnvServiceProvider, FakeBvnServiceProvider>();
            services.AddScoped<IBankServiceProvider, FakeBankServiceProvider>();
            services.AddScoped<IBvnServiceProvider, FakeBvnServiceProvider>();
            services.AddScoped<ICodeGenerator, FakeCodeGenerator>();

            //Filter
            services.AddScoped<AuthFilter>();

            //concrete
            services.AddScoped<IOtpService, OtpService>();
            //services.AddScoped<IPostBridgeProvider, PostBridgeProvider>();
            //services.AddScoped<IMessagePackProvider, MessagePackProvider>();
            //services.AddScoped<IBnvServiceProvider, BvnServiceProvider>();
            //services.AddScoped<IBankServiceProvider, BankServiceProvider>();
            //services.AddScoped<ICodeGenerator, CodeGenerator>();


            var connection = Configuration.GetConnectionString("ApplicationConnection");
            services.AddScoped<IDbConnection>((s) => new SqlConnection(connection));
            services.Configure<SystemSettings>(opt => Configuration.GetSection("SystemSettings").Bind(opt));
            services.Configure<BVNProviderSettings>(opt => Configuration.GetSection("BVNProviderSettings").Bind(opt));
            services.Configure<PostBridgeSettings>(opt => Configuration.GetSection("PostBridgeSettings").Bind(opt));


            services.AddHttpClient("HttpMessageHandler").ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler()
                {
                    AllowAutoRedirect = false,
                    UseDefaultCredentials = true,
                    ClientCertificateOptions = ClientCertificateOption.Manual,
                    ServerCertificateCustomValidationCallback = (message, cert, chain, policy) =>
                    {
                        return true;
                    }
                };
            });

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

        }
    }
}
