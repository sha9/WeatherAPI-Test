namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;
using System.Text.Json.Serialization;

public class CityDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("coord")]
    public CoordinatesDto CoordinatesDto { get; init; } = new CoordinatesDto();

    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;

    [JsonPropertyName("population")]
    public long Population { get; init; }

    [JsonPropertyName("timezone")]
    public long Timezone { get; init; }

    [JsonPropertyName("sunrise")]
    public long Sunrise { get; init; }

    [JsonPropertyName("sunset")]
    public long Sunset { get; init; }
}

