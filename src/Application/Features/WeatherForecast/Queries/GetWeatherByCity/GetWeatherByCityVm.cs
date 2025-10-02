using Framna.Application.Features.WeatherForecast.Shared;

namespace Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;

public class GetWeatherByCityVm()
{
    public WeatherSummaryVm WeatherSummary { get; init; } = new WeatherSummaryVm();
}
