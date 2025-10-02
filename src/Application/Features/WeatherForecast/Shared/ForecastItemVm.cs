namespace Framna.Application.Features.WeatherForecast.Shared;

public class ForecastItemVm
{
    public DateTime Time { get; init; }
    public string Temperature { get; init; } = string.Empty;
    public string TemperatureFeelsLike { get; init; } = string.Empty;
    public string TemperatureMin { get; init; } = string.Empty;
    public string TemperatureMax { get; init; } = string.Empty;
    public int HumidityPercentage { get; init; }
    public int CloudsPercentage { get; init; }
    public double WindSpeed { get; init; }
    public int WindDirectionInDegrees { get; init; }
    public double WindGust { get; init; }
    public double RainInMiliMeterLast3H { get; init; }
    public double SnowInMiliMeterLast3H { get; init; }
    public List<WeatherVm> Weathers { get; init; } = [];
    public string DayOrNight { get; init; } = string.Empty;
}
