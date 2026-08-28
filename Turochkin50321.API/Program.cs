
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;

namespace Turochkin50321.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            var connStr = builder.Configuration.GetConnectionString("Default");

            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlite(connStr);
            });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var db =
                    scope.ServiceProvider
                        .GetRequiredService<AppDbContext>();

                await db.Database.MigrateAsync();
            }

            await DbInitializer.SetupData(app);

            app.Run();
        }
    }
}
