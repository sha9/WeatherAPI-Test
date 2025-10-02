namespace Framna.Application.Features.WeatherForecast.Shared;

public class WeatherSummaryVm()
{
    public List<ForecastItemVm> Items { get; init; } = [];
    public CityVm City { get; init; } = new CityVm();
}
