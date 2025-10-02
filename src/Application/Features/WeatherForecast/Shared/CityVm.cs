namespace Framna.Application.Features.WeatherForecast.Shared;

public class CityVm
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public long Population { get; init; }
    public string TimeZone { get; init; } = string.Empty;
    public DateTime SunRise { get; init; }
    public DateTime SunSet { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }

}
