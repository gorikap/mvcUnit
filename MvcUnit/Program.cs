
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
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;

namespace MvcUnit
{
    // Entity Framework database context configuration
    public class EntityFrameworkConfig
    {
        public static void Configure()
        {
            // Configure Entity Framework 6 with the connection string
            Database.SetInitializer(new CreateDatabaseIfNotExists<DbContext>());
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.GetSection("ConnectionStrings")
                .GetSection("MvcUnitContext").Value = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=MvcUnitContext-20230718103938; Integrated Security=True; MultipleActiveResultSets=True; AttachDbFilename=|DataDirectory|MvcUnitContext-20230718103938.mdf";

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options => {
                options.EnableEndpointRouting = true;
            });

            // Configure client-side validation settings
            builder.Services.Configure<MvcViewOptions>(options => {
                options.HtmlHelperOptions.ClientValidationEnabled = true;
            });

            // Register components from UnityConfig (replace with built-in DI)
            UnityConfig.RegisterComponents(builder.Services);

            // Register filters (formerly FilterConfig.RegisterGlobalFilters)
            builder.Services.AddMvc(options => {
                FilterConfig.RegisterGlobalFilters(options.Filters);
            });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {})
                .AddNewtonsoftJson(options => {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                })
                .AddRazorRuntimeCompilation();

            // Add support for Razor Pages
            builder.Services.AddRazorPages();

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

            // Register bundles (formerly BundleConfig.RegisterBundles)
            BundleConfig.RegisterBundles(app);

            app.UseRouting();

            app.UseAuthorization();

            // Configure Entity Framework
            EntityFrameworkConfig.Configure();

            // Register routes (formerly RouteConfig.RegisterRoutes)
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapRazorPages();
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Placeholder classes to maintain compatibility with the migrated code
    // These should be updated or moved to separate files as needed

    public static class UnityConfig
    {
        public static void RegisterComponents(IServiceCollection services)
        {
            // Add your service registrations here
            // Example: services.AddScoped<IMyService, MyService>();
        }
    }

    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(Microsoft.AspNetCore.Mvc.Filters.FilterCollection filters)
        {
            // Add your global filters here
            // Example: filters.Add(new HandleErrorAttribute());
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This method is kept for reference but its functionality
            // has been moved to the UseEndpoints configuration in Program.cs
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(WebApplication app)
        {
            // In ASP.NET Core, bundling and minification is typically handled
            // through tools like WebPack, Gulp, or the built-in bundling
            // For compatibility, this method is kept but should be updated
        }
    }

    // ASP.NET Core equivalents for compatibility
// GlobalFilterCollection is no longer needed as we're using Microsoft.AspNetCore.Mvc.Filters.FilterCollection
    public class RouteCollection { }
    public static class AreaRegistration
    {
        public static void RegisterAllAreas()
        {
            // Areas are registered automatically in ASP.NET Core
        }
    }
}