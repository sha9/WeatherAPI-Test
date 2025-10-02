namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class WindDto
{
    [JsonPropertyName("speed")]
    public double Speed { get; init; }

    [JsonPropertyName("deg")]
    public long Deg { get; init; }

    [JsonPropertyName("gust")]
    public double? Gust { get; init; }
}

