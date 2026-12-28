
using Restaurant_System.TestServices;
using Restaurant_System.Infrastructure.Extensions;
using Restaurant_System.Infrastructure.Seeders;
using System.Threading.Tasks;
using Restaurant_System.Application.Extensions;
using FluentValidation.AspNetCore;
using Serilog;

namespace Restaurant_System
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers().AddFluentValidation();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddScoped<IWeatherForecastService , WeatherForecastService>();

            builder.Services.AddApplicationServices();
            builder.Services.AddInfraStructrueServices(builder.Configuration);

            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration
                .MinimumLevel.Override("Microsoft" , Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore" , Serilog.Events.LogEventLevel.Information)
                .WriteTo.Console();
            });
           

            var app = builder.Build();

            var scope = app.Services.CreateScope();
           var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
            await seeder.SeedDataAsync();


            app.UseSerilogRequestLogging();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
