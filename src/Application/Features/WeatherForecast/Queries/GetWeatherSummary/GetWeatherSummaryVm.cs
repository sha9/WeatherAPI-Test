using Framna.Application.Features.WeatherForecast.Shared;

namespace Framna.Application.Features.WeatherForecast.Queries.GetWeatherSummary;

public class GetWeatherSummaryVm()
{
    public List<WeatherSummaryVm> WeatherSummaries { get; init; } = [];
}
