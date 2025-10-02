namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class RainOrSnowDto
{
    [JsonPropertyName("3h")]
    public double The3H { get; init; }
}

