using Framna.Application.Common.Exceptions;
using Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;
using Framna.Application.Features.WeatherForecast.Queries.GetWeatherSummary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Framna.WebApi.Controllers
{
    [ApiController]
    [Route("WeatherForecast")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly ISender _sender;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }
        
        [HttpGet("/weather/summary", Name = "GetWeatherSummary")]
        public async Task<IActionResult> GetWeatherSummary(string unit, double minimumTemperature, string cityIds)
        {
            try
            {
                return Ok(await _sender.Send(new GetWeatherSummaryQuery() { Unit = unit, MinimumTemperature = minimumTemperature, CityIds = cityIds }));
            }
            catch (CityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnitArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (TooManyCitiesArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occured" });
            }
        }

        [HttpGet("/weather/cities/{cityId}", Name = "GetWeatherByCity")]
        public async Task<IActionResult> GetWeatherByCity(long cityId)
        {
            try
            {
                return Ok(await _sender.Send(new GetWeatherByCityQuery() { CityId = cityId }));
            }
            catch (CityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occured" });
            }
        }
    }
}
