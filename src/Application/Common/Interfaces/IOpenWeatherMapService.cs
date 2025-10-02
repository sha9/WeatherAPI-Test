using Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;
using Framna.Domain.Entities;

namespace Framna.Application.Common.Interfaces;

public interface IOpenWeatherMapService
{
    /// <summary>
    /// Returns a list of temperatures for the next 5 days in one specific city.
    /// </summary>
    /// <param name="cityId">id of the given city</param>
    public Task<Forecast> GetWeatherByCity(long cityId, CancellationToken cancellationToken = default);
}
