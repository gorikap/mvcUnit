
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
    
    namespace MvcUnit
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);
                
                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;
                
                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Setup Unity container directly since UnityConfig is missing
                var container = new Unity.UnityContainer();
                // Register your dependencies here
                // container.RegisterType<IService, Service>();

                // Register filters
                // FilterConfig has been removed in the migration to ASP.NET Core
                // Add any needed filters directly here
                builder.Services.AddControllersWithViews(options => {
                    // Add global filters here if needed
                });

                // Register bundles
                builder.Services.AddSingleton<IBundleConfig>(new BundleConfig());

                // Areas are automatically registered with AddControllersWithViews

                var app = builder.Build();
                
                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }
                
                app.UseHttpsRedirection();
                app.UseStaticFiles();
                
                // Add middleware from BundleConfig
                var bundleConfig = app.Services.GetRequiredService<IBundleConfig>();
                bundleConfig.RegisterBundles(app);

                
                app.UseRouting();
                
                app.UseAuthorization();
                
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                
                app.Run();
            }
        }
        
        public class ConfigurationManager
        {
        public static IConfiguration Configuration { get; set; }
    }

    // Interface for bundle configuration
    public interface IBundleConfig
    {
        void RegisterBundles(IApplicationBuilder app);
    }

    // Implementation of bundle configuration for ASP.NET Core
    public class BundleConfig : IBundleConfig
    {
        public void RegisterBundles(IApplicationBuilder app)
        {
            // Implementation for bundle registration in ASP.NET Core
            // This is where you would configure bundling middleware
        }
    }
    }