using Microsoft.Extensions.DependencyInjection;
using Restaurant_System.Application.Interfaces;
using Restaurant_System.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IRestaurantsService, RestaurantsService>();
            services.AddAutoMapper(typeof(ApplicationServicesExtensions).Assembly);
        }
    }
}
