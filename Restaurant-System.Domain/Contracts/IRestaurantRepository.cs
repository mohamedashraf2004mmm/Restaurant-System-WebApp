using Restaurant_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Domain.Contracts
{
    public interface IRestaurantRepository
    {
        Task<IEnumerable<Restaurant>> GetAllAsync();
        Task<Restaurant> GetRestaurantByIdAsync(int id);
        Task<int> CreateRestaurantAsync(Restaurant restaurantEntity);
        Task DeleteRestaurantAsync(Restaurant restaurantEntity);
    }
}
