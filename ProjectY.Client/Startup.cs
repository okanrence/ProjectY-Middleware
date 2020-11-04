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
using ProjectY.Middleware.Client;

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

            services.AddDependencies(Configuration);
            services.AddHttpHandlers();
            services.AddDistributedSqlServerCache(options =>
            {
                options.ConnectionString =
                   Configuration.GetConnectionString("CacheConnection");
                options.SchemaName = "dbo";
                options.TableName = "AppCache";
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
