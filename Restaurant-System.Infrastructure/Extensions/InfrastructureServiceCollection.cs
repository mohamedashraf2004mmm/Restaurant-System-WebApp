using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurant_System.Infrastructure.Persistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Infrastructure.Extensions
{
    public static class InfrastructureServiceCollection
    {
        public static void AddInfraStructrueServices(this IServiceCollection services , IConfiguration configuration) 
        {
            var connectionString = configuration.GetConnectionString("RestauranDbConnection");
            services.AddDbContext<RestaurantDbContext>(opt =>
            {
                opt.UseSqlServer(connectionString);
            });
        }
    }
}
