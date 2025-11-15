using Microsoft.AspNetCore.Mvc;
using WebAppWeather.Services;

namespace WebAppWeather.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurrentWeatherController : Controller
    {
        private readonly IWeatherService _weatherService;

        public CurrentWeatherController(IWeatherService weatherService) 
        { 
            _weatherService = weatherService;
        }

        [HttpGet("currentWeather")]
        public async Task<IActionResult> GetCurrentWeather([FromQuery] double? lat, [FromQuery] double? lon)
        {
            if (lat == null || lon == null)
            {
                return BadRequest("Параметры lat и lon обязательны.");
            }
            try
            {
                var weather = await _weatherService.GetCurrentWeatherAsync(lat.Value, lon.Value);
                return Ok(weather);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, $"Ошибка при обращении к WeatherAPI: {ex.Message}");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("weatherForecast")]
        public async Task<IActionResult> GetWeatherForecast([FromQuery] double? lat, [FromQuery] double? lon)
        {
            if(lat == null || lon == null)
            {
                return BadRequest("Параметры lat и lon обязательны.");
            }
            try
            {
                var weather = await _weatherService.GetWeatherForecastAsync(lat.Value, lon.Value);
                return Ok(weather);
            }
            catch(HttpRequestException ex)
            {
                return StatusCode(503, $"Ошибка при обращении к WeatherAPI: {ex.Message}");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
