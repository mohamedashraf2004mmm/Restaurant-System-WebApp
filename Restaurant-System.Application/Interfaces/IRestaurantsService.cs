using Restaurant_System.Application.DTOs;
using Restaurant_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Interfaces
{
    public interface IRestaurantsService
    {
        public Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync();
        public Task<RestaurantDto?> GetRestaurantAsync(int id);
        public Task<int> CreateRestaurantAsync(CreateRestaurantDto restaurantDto);
    }
}
