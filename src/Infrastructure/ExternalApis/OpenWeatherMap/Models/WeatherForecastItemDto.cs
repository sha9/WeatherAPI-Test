namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public class WeatherForecastItemDto
{
    [JsonPropertyName("dt")]
    public long Dt { get; init; }

    [JsonPropertyName("main")]
    public MainClassDto Main { get; init; } = new MainClassDto();

    [JsonPropertyName("weather")]
    public List<WeatherDto> WeatherDto { get; init; } = [];

    [JsonPropertyName("clouds")]
    public CloudsDto Clouds { get; init; } = new CloudsDto();

    [JsonPropertyName("wind")]
    public WindDto Wind { get; init; } = new WindDto();

    [JsonPropertyName("visibility")]
    public long Visibility { get; init; }

    [JsonPropertyName("pop")]
    public double Pop { get; init; }

    [JsonPropertyName("sys")]
    public SysDto Sys { get; init; } = new SysDto();

    [JsonPropertyName("dt_txt")]
    public string DtTxt { get; init; } = string.Empty;

    [JsonPropertyName("rain")]
    public RainOrSnowDto? Rain { get; init; }
    [JsonPropertyName("snow")]
    public RainOrSnowDto? Snow { get; init; }
}