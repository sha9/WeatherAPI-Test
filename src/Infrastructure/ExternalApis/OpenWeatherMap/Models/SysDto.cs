namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

using System.Text.Json.Serialization;

public class SysDto
{
    [JsonPropertyName("pod")]
    public string Pod { get; init; } = string.Empty;
}

