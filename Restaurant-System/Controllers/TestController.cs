using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Restaurant_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("{num}")]
        public ActionResult<bool> GetFiveNumbers(int num, CancellationToken ct)
        {
            var flag = false;
            var list = new List<int>() { 1, 2, 3, 4, 5 };
            for (int i = 0; i < list.Count(); i++)
            {
                if (list[i] == num)
                {
                    flag = true;
                    break;
                }
            }
            return flag ? Ok() : new NotFoundObjectResult(num);
        }
    }
}
