using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Security.Claims;
using Turochkin50321.UI.Data;
using Turochkin50321.UI.Middleware;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/log.txt", rollingInterval:RollingInterval.Day).CreateLogger();

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            
            
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            IdentityBuilder identityBuilder = builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
                { options.SignIn.RequireConfirmedAccount = true;
                  options.Password.RequireDigit = false;
                    options.Password.RequireDigit = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>();
            
            builder.Services.AddAuthorization(opt =>
            {
                opt.AddPolicy("admin", p =>
                p.RequireClaim(ClaimTypes.Role, "admin"));
            });

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            builder.Services.AddTransient<IEmailSender, NoOpEmailSender>();

            //builder.Services.AddTransient<IProductService, MemoryProductService>();

            //builder.Services.AddTransient<ICategoryService, MemoryCategoryService>();

            builder.Services.AddHttpClient<IProductService, ApiProductService>(opt => opt.BaseAddress=new Uri("https://localhost:7002/api/XRays"));

            builder.Services
                .AddHttpClient<IManufacturerService, ApiManufacturerService>(opt =>
                    opt.BaseAddress =
                    new Uri("https://localhost:7002/api/Manufacturers"));

            builder.Services
                .AddHttpClient<IEquipmentService, ApiEquipmentService>(opt =>
                    opt.BaseAddress =
                    new Uri("https://localhost:7002/api/Equipments"));

            builder.Services
                .AddHttpClient<IEquipmentStatusService, ApiEquipmentStatusService>(opt =>
                    opt.BaseAddress =
                    new Uri("https://localhost:7002/api/EquipmentStatuses"));

            builder.Services
                .AddHttpClient<ILifecycleEventService, ApiLifecycleEventService>(opt =>
                    opt.BaseAddress =
                        new Uri("https://localhost:7002/api/LifecycleEvents"));

            builder.Services
                .AddHttpClient<IMaintenanceRecordService, ApiMaintenanceRecordService>(opt =>
                    opt.BaseAddress =
                        new Uri("https://localhost:7002/api/MaintenanceRecords"));

            builder.Services
                .AddHttpClient<IRepairRecordService, ApiRepairRecordService>(opt =>
                    opt.BaseAddress =
                        new Uri("https://localhost:7002/api/RepairRecords"));

            builder.Services
                .AddHttpClient<IDashboardService, ApiDashboardService>(opt =>
                    opt.BaseAddress =
                        new Uri("https://localhost:7002/api/Dashboard"));

            builder.Services
                .AddHttpClient<IEquipmentRequestService, ApiEquipmentRequestService>(opt =>
                    opt.BaseAddress =
                        new Uri("https://localhost:7002/api/EquipmentRequests"));

            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(opt => opt.BaseAddress =new Uri("https://localhost:7002/api/Categories"));

            builder.Services.AddControllersWithViews();

            builder.Services.AddRazorPages(options =>
            {
                options.Conventions.AuthorizeAreaFolder(
                    "Admin",
                    "/",
                    "admin");
            });

            var app = builder.Build();

            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseLogger();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.UseSession();

            app.MapControllerRoute(
                 name: "catalog",
                pattern: "Catalog/{category?}",
                defaults: new { controller = "Catalog", action = "Index" });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages()
               .WithStaticAssets();

            await DbInitializer.SetupIdentityAdmin(app);

            app.Run();
        }
    }
}
