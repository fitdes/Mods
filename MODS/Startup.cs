using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MODS.Utils.TestEngDb;
using React.AspNet;

namespace MODS
{
    //configures program startup
    public class Startup
    {
        public Startup(IHostingEnvironment env)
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

            services.AddMvc()
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            //session storage
            services.AddSession(options =>
            {
                options.Cookie.IsEssential = true;  //ensure session storage still works even if user has "do not track" option enabled in browser
                options.IdleTimeout = TimeSpan.FromMinutes(120);
            });

            //EF core db connection
            services.AddDbContext<TestEngContext>(options =>
                options.UseSqlServer(ConfigurationRoot.GetConnectionString("TestEngContext")));
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
            }
            app.UseHsts();
            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseSession();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });

            ConnectionString = ConfigurationRoot["ConnectionStrings:TestEngContext"];
        }
    }
}
