using AutoMapper;
using Framna.Application.Common.Exceptions;
using Framna.Application.Common.Interfaces;
using Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;
using Framna.Domain.Entities;
using Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Framna.Infrastructure.Services;

public class OpenWeatherMapService : IOpenWeatherMapService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenWeatherMapService> _logger;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public OpenWeatherMapService(HttpClient httpClient, ILogger<OpenWeatherMapService> logger, IMapper mapper, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _mapper = mapper;
        _configuration = configuration;
    }
    public async Task<Forecast> GetWeatherByCity(long cityId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var url = $"forecast?id={cityId}&appid={_configuration["OpenWeatherMap:ApiKey"]}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode) 
            {
                _logger.LogWarning($"{nameof(GetWeatherByCity)} returned {response.StatusCode} for cityId: {cityId}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound) throw new CityNotFoundException(cityId);

                if (response.StatusCode == HttpStatusCode.InternalServerError) throw new Exception("Service issue");

                // TODO: other errors we should log ?

                return null!;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            // TODO: we can cache and reuse the JsonSerializerOptions 
            var dto = JsonSerializer.Deserialize<WeatherByCityDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // map to forecast
            return _mapper.Map<Forecast>(dto, opt =>
            {
                opt.Items["Unit"] = UnitEnum.Kelvin; // default unit value
            });
        }
        catch (Exception ex) 
        {
            _logger.LogError(ex, $"Error calling: {nameof(GetWeatherByCity)}, with parameter cityId: {cityId}");
            throw;
        }
    }
}
