using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Restaurant_System.Application.Commands.CreateRestaurant;
using Restaurant_System.Application.Commands.DeleteRestaurant;
using Restaurant_System.Application.DTOs;
using Restaurant_System.Application.Queries.GetAllRestaurants;
using Restaurant_System.Application.Queries.GetRestaurantById;
using System.Threading.Tasks;
//using MediatR;

namespace Restaurant_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RestaurantsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var restaurants = await _mediator.Send(new GetAllRestaurantsQuery());
            return Ok(restaurants);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetRestaurant(int id)
        {
            var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(id));
            if (restaurant != null) return Ok(restaurant);
            else return NotFound();

        }
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant([FromBody]CreateRestaurantCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetRestaurant), new { id }, null);
        }
        [HttpPost("{id}")]
        public async Task<IActionResult> DeleteRestaurant([FromRoute]int id)
        {
            var isDeleted = await _mediator.Send(new DeleteRestaurantCommand(id));
            if (isDeleted) return NoContent();
            else return NotFound();
        }
    }
}
