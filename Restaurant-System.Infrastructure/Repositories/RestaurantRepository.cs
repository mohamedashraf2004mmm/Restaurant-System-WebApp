using Microsoft.EntityFrameworkCore;
using Restaurant_System.Domain.Contracts;
using Restaurant_System.Domain.Entities;
using Restaurant_System.Infrastructure.Persistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Infrastructure.Repositories
{
    internal class RestaurantRepository : IRestaurantRepository
    {
        private readonly RestaurantDbContext _dbContext;

        public RestaurantRepository(RestaurantDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> CreateRestaurantAsync(Restaurant restaurantEntity)
        {
            _dbContext.Restaurants.Add(restaurantEntity);
            await _dbContext.SaveChangesAsync();
            return restaurantEntity.Id;
        }

        public async Task DeleteRestaurantAsync(Restaurant restaurantEntity)
        {
            _dbContext.Remove(restaurantEntity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            var restaurants = await _dbContext.Restaurants.Include(r => r.Dishes).ToListAsync();
            return restaurants;
        }

        public async Task<Restaurant?> GetRestaurantByIdAsync(int id)
        {
            var restaurant = await _dbContext.Set<Restaurant>()
                .Include(r => r.Dishes)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            return restaurant;
        }
    }
}
