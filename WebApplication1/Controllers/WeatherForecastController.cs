using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("hello")]
        public IActionResult Hello() => Ok("hello");

        [HttpGet("Student")]
        public IActionResult Student() => Ok(new { FirstName = "Juliana Marie", LastName = "Damicog", Course = "BSIT", Section = "32E1" });


        [HttpPost("hello")]
        public IActionResult Hello([FromBody] HelloPostRequest greeting) => Ok(new { value = greeting });

        [HttpPut("hello")]
        public IActionResult HelloPut([FromBody] HelloPutRequest greeting)
        {
            return Ok(new
            {
                Name = greeting.Name,
                DateNow = DateTime.Now
            });
        }

        [HttpDelete("hello")]
        public IActionResult Hello(int id) => Ok(new {id = id, message = "id not found." });

        [HttpGet("hello/{name}")]
        public IActionResult Hello(string name) => Ok(new { value = "Hello " + name });

        [HttpGet("hello-again")]
        public IActionResult HelloAgain([FromQuery] string name) => Ok(new { value = "hello again " + name });
    }
}

