namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;
using System.Text.Json.Serialization;

public class CoordinatesDto
{
    [JsonPropertyName("lat")]
    public double Lat { get; init; }

    [JsonPropertyName("lon")]
    public double Lon { get; init; }
}

