namespace Framna.Application.Features.WeatherForecast.Shared;

public class WeatherVm
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
}
