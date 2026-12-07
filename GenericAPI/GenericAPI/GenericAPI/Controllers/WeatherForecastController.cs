using Microsoft.AspNetCore.Mvc;

namespace GenericAPI.Controllers
{
    [ApiController]
    [Route("/")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet("GetWeatherForecast")]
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

        [HttpPost("ModifySomething/{resourceId}")]
        public string GetSecretMiddleware([FromRoute] string resourceId)
        {
            HttpContext.Request.Headers.TryGetValue("secret-key", out var key);
            var identity = User.Identities.FirstOrDefault(x => x.IsAuthenticated);

            return $"YOU HAVE MODIFIED RESOURCE \"{resourceId}\" WITH USER - \"{identity?.NameClaimType}\"; ROLE: \"{identity?.RoleClaimType}\"; WITH A SECRET: {key}";
        }
    }
}
