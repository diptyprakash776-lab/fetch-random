using Microsoft.AspNetCore.Mvc;

namespace RandomApi.Controllers
{
    [ApiController]
    [Route("random")]
    public class RandomController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var random = new Random();

            return Ok(new
            {
                number = random.Next(1000, 10000),
                generatedAt = DateTime.UtcNow
            });
        }
    }
}