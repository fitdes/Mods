using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json.Serialization;
using Serilog;

namespace MODS
{
    //configures program startup
    public class Startup
    {
        public Startup(Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            ConfigurationRoot = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appSettings.json")
                .Build();
        }

        public IConfiguration Configuration; // { get; }

        public IConfigurationRoot ConfigurationRoot { get; set; }

        public static string ConnectionString { get; private set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddMemoryCache();

            services.AddRazorPages()
                .AddNewtonsoftJson(options => 
                    options.SerializerSettings.ContractResolver = new DefaultContractResolver());

            //session storage
            services.AddSession(options =>
            {
                options.Cookie.IsEssential = true;  //ensure session storage still works even if user has "do not track" option enabled in browser
                options.IdleTimeout = TimeSpan.FromMinutes(120);
            });

            //EF core db connection --> get connection string from configuration
            var connectionString = ConfigurationRoot.GetConnectionString("TestEngContext");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                Log.Fatal("Database connection string 'TestEngContext' not found in configuration");
                throw new InvalidOperationException("Database connection string not configured");
            }

            services.AddDbContext<TestEngContext>(options =>
                options.UseSqlServer(connectionString)
                    .UseLazyLoadingProxies());

            services.AddHealthChecks()
                .AddDbContextCheck<TestEngContext>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            // Add Serilog request logging
            app.UseSerilogRequestLogging();

            //app.UseHttpsRedirection();
            app.UseStaticFiles();
            
            app.UseRouting();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapHealthChecks("/health");
            });

            ConnectionString = ConfigurationRoot["ConnectionStrings:TestEngContext"] 
                ?? throw new InvalidOperationException("Connection string not found");
            
            Log.Information("MODS application started successfully");
        }
    }
}
