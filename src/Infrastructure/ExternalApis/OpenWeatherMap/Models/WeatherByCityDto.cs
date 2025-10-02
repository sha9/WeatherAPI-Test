namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

public class WeatherByCityDto
{
    [JsonPropertyName("cod")]
    public string Cod { get; init; } = string.Empty;

    [JsonPropertyName("message")]
    public long Message { get; init; }

    [JsonPropertyName("cnt")]
    public long Cnt { get; init; }

    [JsonPropertyName("list")]
    public List<WeatherForecastItemDto> WeatherForecastItemDto { get; init; } = [];

    [JsonPropertyName("city")]
    public CityDto CityDto { get; init; } = new CityDto();
}