namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class MainClassDto
{
    [JsonPropertyName("temp")]
    public double Temp { get; init; }

    [JsonPropertyName("feels_like")]
    public double FeelsLike { get; init; }

    [JsonPropertyName("temp_min")]
    public double TempMin { get; init; }

    [JsonPropertyName("temp_max")]
    public double TempMax { get; init; }

    [JsonPropertyName("pressure")]
    public long Pressure { get; init; }

    [JsonPropertyName("sea_level")]
    public long? SeaLevel { get; init; }

    [JsonPropertyName("grnd_level")]
    public long? GrndLevel { get; init; }

    [JsonPropertyName("humidity")]
    public long Humidity { get; init; }

    [JsonPropertyName("temp_kf")]
    public double TempKf { get; init; }
}

