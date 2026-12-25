using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurant_System.Application.DTOs;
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
        private readonly IMapper _mapper;

        public RestaurantsService(IRestaurantRepository restaurantRepository
            ,ILogger<RestaurantsService>logger
            ,IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public Task<int> CreateRestaurantAsync(CreateRestaurantDto restaurantDto)
        {
            _logger.LogInformation("Creating new restaurant ....");
            var restaurant = _mapper.Map<Restaurant>(restaurantDto);

            return _restaurantRepository.CreateRestaurantAsync(restaurant);
        }

        public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync()
        {
            _logger.LogInformation("Getting all restaurants");
            var restaurants = await _restaurantRepository.GetAllAsync();

            //var restaurantsDto = restaurants.Select(r => new RestaurantDto()
            //{
            //    Category = r.Category,
            //    Description = r.Description,
            //    Id = r.Id,
            //    Name = r.Name,
            //    Street = r.Address?.Street,
            //    City = r.Address?.City,
            //    PostalCode = r.Address?.PostalCode,
            //    HasDelivery = r.HasDelivery,
            //    Dishes = r.Dishes.Select(d => new DishDto()
            //    {
            //        Calories = d.Calories,
            //        Price = d.Price,
            //        Id = d.Id,
            //        Name = d.Name,
            //    }).ToList()
            //});

            var restaurnatsDto = _mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
            return restaurnatsDto;
        }

        public async Task<RestaurantDto?> GetRestaurantAsync(int id)
        {
            _logger.LogInformation($"Getting restaurant {id}");
            var restaurant = await _restaurantRepository.GetRestaurantByIdAsync(id);
            if(restaurant == null)
            {
                return null;
            }
            else {
                //var restaurantDto = new RestaurantDto()
                //{
                //    Category = restaurant.Category,
                //    Description = restaurant.Description,
                //    Name = restaurant.Name,
                //    Id = restaurant.Id,
                //    Street = restaurant.Address?.Street,
                //    City = restaurant.Address?.City,
                //    PostalCode = restaurant.Address?.PostalCode,
                //    HasDelivery = restaurant.HasDelivery,
                //    Dishes = restaurant.Dishes.Select(d => new DishDto()
                //    {
                //        Calories = d.Calories,
                //        Price = d.Price,
                //        Id = d.Id,
                //        Name = d.Name
                //    }).ToList()
                //};
                var restaurantDto = _mapper.Map<RestaurantDto>(restaurant);
                return restaurantDto;
            }
        }
    }
}
