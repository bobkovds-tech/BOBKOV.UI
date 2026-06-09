using BOBKOV.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BOBKOV.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connStr = builder.Configuration.GetConnectionString("Defailt");
            builder.Services.AddDbContext<AppDbContext>(opt => { opt.UseSqlite(connStr); });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();

            app.MapControllers();

            await DbInitializer.SetupData(app);

            app.Run();
        }
    }
}
