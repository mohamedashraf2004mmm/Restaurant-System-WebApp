using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurant_System.Application.Commands.CreateRestaurant;
using Restaurant_System.Application.DTOs;
using Restaurant_System.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Queries.GetRestaurantById
{
    public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery,RestaurantDto?>
    {
        private readonly ILogger<CreateRestaurantCommandHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IRestaurantRepository _restaurantRepository;

        public GetRestaurantByIdQueryHandler(ILogger<CreateRestaurantCommandHandler> logger,
          IMapper mapper, IRestaurantRepository restaurantRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _restaurantRepository = restaurantRepository;
        }

        public async Task<RestaurantDto?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting restaurant {Id}" , request.Id);
            var restaurant = await _restaurantRepository.GetRestaurantByIdAsync(request.Id);
            if (restaurant == null)
            {
                return null;
            }
            else
            {
                var restaurantDto = _mapper.Map<RestaurantDto>(restaurant);
                return restaurantDto;
            }
        }
    }
}
