using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Restaurant_System.Application.Commands;
using Restaurant_System.Application.Commands.CreateRestaurant;
using Restaurant_System.Application.Validations;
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
            var appAssembly = typeof(ApplicationServicesExtensions).Assembly;

            // services.AddScoped<IRestaurantsService, RestaurantsService>();

            services.AddMediatR(typeof(ApplicationServicesExtensions).Assembly);
            services.AddAutoMapper(appAssembly);
            services.AddValidatorsFromAssembly(appAssembly);
            
        }
    }
}
