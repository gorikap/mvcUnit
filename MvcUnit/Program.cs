
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using WebMarkupMin.AspNetCore8;
using WebOptimizer;

namespace MvcUnit
{
    // Custom HandleErrorAttribute to replace System.Web.Mvc.HandleErrorAttribute
    public class HandleErrorAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.ExceptionHandled)
                return;

            // Default view is "Error"
            string viewName = "Error";

            // Set the result to a view
            context.Result = new ViewResult
            {
                ViewName = viewName
            };

            // Mark exception as handled
            context.ExceptionHandled = true;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add connection strings from Web.config
            // Register DbContext with connection string from configuration
            var connectionString = builder.Configuration.GetConnectionString("MvcUnitContext");
            builder.Services.AddSingleton<MvcUnitContext>(provider => new MvcUnitContext(connectionString));

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options => {
                options.Filters.Add(new HandleErrorAttribute());
            })
            .AddNewtonsoftJson(options => {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            // Client validation settings
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Configure global filters here if needed
                });

            // Add bundling support
            builder.Services.AddWebOptimizer();

            // Add Entity Framework 6 support
            builder.Services.AddEntityFramework();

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
            app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Register routes
            app.UseEndpoints(endpoints =>
            {
                // Register areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Database context class
    public class MvcUnitContext : DbContext
    {
        public MvcUnitContext(string connectionString) : base(connectionString)
        {
        }

        // Define your DbSets here
    }

    // These classes are no longer needed as their functionality is now configured directly in Program.cs
    // They are kept for reference during migration

    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This method is no longer needed in ASP.NET Core
            // Routes are configured in the UseEndpoints section
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // This method is no longer needed in ASP.NET Core
            // Bundles are configured through WebOptimizer
        }
    }

    // Compatibility types - these can be removed once migration is complete
    public class GlobalFilterCollection : List<object>
    {
    }

    public class RouteCollection
    {
    }

    public class BundleCollection
    {
    }

    public static class AreaRegistration
    {
        public static void RegisterAllAreas()
        {
            // This method is no longer needed in ASP.NET Core
            // Areas are registered through MapControllerRoute
        }
    }

    // Extension methods for service registration
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEntityFramework(this IServiceCollection services)
        {
            // Configure Entity Framework 6 (not EF Core)
            return services;
        }
    }
}