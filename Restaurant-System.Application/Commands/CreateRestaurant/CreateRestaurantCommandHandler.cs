using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurant_System.Application.DTOs;
using Restaurant_System.Domain.Contracts;
using Restaurant_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Commands.CreateRestaurant
{
    public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
    {
        private readonly ILogger<CreateRestaurantCommandHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IRestaurantRepository _restaurantRepository;

        public CreateRestaurantCommandHandler(ILogger<CreateRestaurantCommandHandler>logger,
           IMapper mapper , IRestaurantRepository restaurantRepository )
        {
            _logger = logger;
            _mapper = mapper;
            _restaurantRepository = restaurantRepository;
        }
        public Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new restaurant {@Restaurant}" , request);
            var restaurant = _mapper.Map<Restaurant>(request);

            return _restaurantRepository.CreateRestaurantAsync(restaurant);
        }
    }
}
