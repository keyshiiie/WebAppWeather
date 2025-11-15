using Microsoft.AspNetCore.Mvc;
using WebAppWeather.Services;

namespace WebAppWeather.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GeoCoordinatesController : Controller
    {
        private readonly IGeoCoordinetesService _geoCoordinetesService;
       
        public GeoCoordinatesController(IGeoCoordinetesService geoCoordinetesService)
        {
            _geoCoordinetesService = geoCoordinetesService;
        }

        [HttpGet("listroot")]
        public async Task<IActionResult> GetListRoot([FromQuery] string namePlace)
        {
            if (string.IsNullOrWhiteSpace(namePlace))
            {
                return BadRequest("Название места обязательно указывается.");
            }
            try
            {
                var listRoot = await _geoCoordinetesService.GetListPlacesByNameAsync(namePlace);
                return Ok(listRoot);
            }
            catch(HttpRequestException ex)
            {
                return StatusCode(503, $"Ошибка при обращении к сервису OpenCage Geocoding and Geosearch: {ex.Message}");
            }
            catch (Exception ex) 
            { 
                return StatusCode(500, ex.Message);
            }
        }
    }
}
