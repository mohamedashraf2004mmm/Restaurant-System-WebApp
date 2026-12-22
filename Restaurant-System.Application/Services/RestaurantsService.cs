using Microsoft.Extensions.Logging;
using Restaurant_System.Application.Interfaces;
using Restaurant_System.Domain.Contracts;
using Restaurant_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Services
{
    internal class RestaurantsService : IRestaurantsService
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly ILogger<RestaurantsService> _logger;

        public RestaurantsService(IRestaurantRepository restaurantRepository
            ,ILogger<RestaurantsService>logger)
        {
            _restaurantRepository = restaurantRepository;
            _logger = logger;
        }
        public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
        {
            _logger.LogInformation("Getting all restaurants");
            var restaurants = await _restaurantRepository.GetAllAsync();
            return restaurants;
        }

        public Task<Restaurant?> GetRestaurantAsync(int id)
        {
            _logger.LogInformation($"Getting restaurant {id}");
            var restaurant = _restaurantRepository.GetRestaurantByIdAsync(id);
            if(restaurant == null)
            {
                return null;
            }
            else { return restaurant; }
        }
    }
}
