namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class CloudsDto
{
    [JsonPropertyName("all")]
    public long All { get; init; }
}

