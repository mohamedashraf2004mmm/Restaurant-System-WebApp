using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant_System.Application.DTOs;
using Restaurant_System.Application.Interfaces;
using System.Threading.Tasks;

namespace Restaurant_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantsService _restaurantsService;

        public RestaurantsController(IRestaurantsService restaurantsService)
        {
            _restaurantsService = restaurantsService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var restaurants = await _restaurantsService.GetAllRestaurantsAsync();
            return Ok(restaurants);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetRestaurant(int id)
        {
            var restauant = await _restaurantsService.GetRestaurantAsync(id);
            if (restauant != null) return Ok(restauant);
            else return NotFound();

        }
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant([FromBody]CreateRestaurantDto restaurantDto)
        {
            var id = await _restaurantsService.CreateRestaurantAsync(restaurantDto);
            return CreatedAtAction(nameof(GetRestaurant), new { id }, null);
        }
    }
}
