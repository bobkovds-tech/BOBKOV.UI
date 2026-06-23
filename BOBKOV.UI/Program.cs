using System.Security.Claims;
using BOBKOV.UI.Data;
using BOBKOV.UI.Middleware;
using BOBKOV.UI.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace BOBKOV.UI
{
    public class Program //https://github.com/bobkovds-tech/BOBKOV.UI.git
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            //builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(""));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddAuthorization(opt =>
            {
                opt.AddPolicy("admin", p => p.RequireClaim(ClaimTypes.Role, "admin"));
            });

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            builder.Services.AddSingleton<IEmailSender, NoOpEmailSender>();

            //builder.Services.AddTransient<IProductService, MemoryProductService>();
            //builder.Services.AddTransient<ICategoryService, MemoryCategoryService>();

            builder.Services.AddHttpClient<IProductService, ApiProductService>(
                opt => opt.BaseAddress = new Uri("https://localhost:7002/api/Dishes"));
            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(
                opt => opt.BaseAddress = new Uri("https://localhost:7002/api/Categories"));

            builder.Services.AddControllersWithViews();

            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios,
                // see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseLogger();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            await DbInit.SetupIdentityAdmin(app);

            app.Run();
        }
    }
}
