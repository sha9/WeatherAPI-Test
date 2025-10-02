namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class WeatherDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("main")]
    public string Main { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; init; } = string.Empty;
}

