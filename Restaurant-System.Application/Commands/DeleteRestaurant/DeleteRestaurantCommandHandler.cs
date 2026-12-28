using MediatR;
using Microsoft.Extensions.Logging;
using Restaurant_System.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Commands.DeleteRestaurant
{
    public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand,bool>
    {
        private readonly ILogger<DeleteRestaurantCommandHandler> _logger;
        private readonly IRestaurantRepository _restaurantRepository;

        public DeleteRestaurantCommandHandler(ILogger<DeleteRestaurantCommandHandler>logger,
            IRestaurantRepository restaurantRepository)
        {
            _logger = logger;
            _restaurantRepository = restaurantRepository;
        }
        public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting restaurant {Id}" , request.Id);
            var restaurnat = await _restaurantRepository.GetRestaurantByIdAsync(request.Id);
            if(restaurnat is null)
            {
                return false;
            }
            else
            {
              await  _restaurantRepository.DeleteRestaurantAsync(restaurnat);
                return true;
            }
        }

    }
}
