using AutoMapper;
using Framna.Application.Common.Exceptions;
using Framna.Application.Common.Helpers;
using Framna.Application.Common.Interfaces;
using Framna.Application.Features.WeatherForecast.Shared;
using Framna.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Framna.Application.Features.WeatherForecast.Queries.GetWeatherSummary;

public class GetWeatherSummaryQuery : IRequest<GetWeatherSummaryVm>
{
    public string Unit { get; set; } = "celsius";
    public double MinimumTemperature { get; init; } = 0;
    public string CityIds { get; init; } = string.Empty;
}

public class GetWeatherSummaryQueryHandler : IRequestHandler<GetWeatherSummaryQuery, GetWeatherSummaryVm>
{
    private readonly IOpenWeatherMapService _openWeatherMapService;
    private readonly IMapper _mapper;
    private readonly ILogger<GetWeatherSummaryQueryHandler> _logger;
    private readonly ICacheService _cacheService;
    public GetWeatherSummaryQueryHandler(IOpenWeatherMapService openWeatherMapService, IMapper mapper, ICacheService cacheService, ILogger<GetWeatherSummaryQueryHandler> logger)
    {
        _openWeatherMapService = openWeatherMapService;
        _mapper = mapper;
        _cacheService = cacheService;
        _logger = logger;
    }
    public async Task<GetWeatherSummaryVm> Handle(GetWeatherSummaryQuery request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrEmpty(request.CityIds)) throw new ArgumentException($"{nameof(request.CityIds)} is null or empty, cant proceed");

        if (!request.Unit.Equals("celsius", StringComparison.CurrentCultureIgnoreCase) && 
            !request.Unit.Equals("fahrenheit", StringComparison.CurrentCultureIgnoreCase) && 
            !request.Unit.Equals("kelvin", StringComparison.CurrentCultureIgnoreCase)) 
                throw new UnitArgumentException(request.Unit);

        // TODO: should we do a checkup on temperature is too high or low ?

        request.Unit = ProcessUnitParameter(request.Unit);

        try
        {
            var vm = new GetWeatherSummaryVm();

            if (!request.CityIds.Contains(','))
            {
                vm.WeatherSummaries.Add(await GetWeatherSummary(request.CityIds, request.Unit, request.MinimumTemperature, cancellationToken));
                return vm;
            }

            var cityIdList = request.CityIds
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            if (cityIdList.Count > 3) throw new TooManyCitiesArgumentException();

            foreach (var cityId in cityIdList)
                vm.WeatherSummaries.Add(await GetWeatherSummary(cityId, request.Unit, request.MinimumTemperature, cancellationToken));

            return vm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occured in {nameof(GetWeatherSummaryQueryHandler)}");
            throw;
        }
    }

    private static string ProcessUnitParameter(string unit)
    {
        unit = unit.ToLower();
        return char.ToUpper(unit[0]) + unit.Substring(1);
    }

    public async Task<WeatherSummaryVm> GetWeatherSummary(string cityId, string unit, double minimumTemperature, CancellationToken cancellationToken)
    {
        var forecast = await ForecastHelper.GetForecast(GetLongFromString(cityId), _cacheService, _openWeatherMapService, cancellationToken);

        var filteredDetails = forecast.Details
            .Where(x => TemperatureHelper.GetConvertedTemperature(x.Temperature, x.Unit, TemperatureHelper.GetUnitEnum(unit)) > minimumTemperature)
            .Select(x => new ForecastItem(
                x.TimeOfForecastedData,
                x.Unit,
                x.Temperature,
                x.TemperatureFeelsLike,
                x.TemperatureMin,
                x.TemperatureMax,
                x.HumidityPercentage,
                x.CloudsPercentage,
                x.WindSpeed,
                x.WindDirectionInDegrees,
                x.WindGust,
                x.RainInMiliMeterLast3H,
                x.SnowInMiliMeterLast3H,
                x.Weathers,
                x.DayOrNight
            )).ToList();

        var filteredForecast = new Forecast(filteredDetails, forecast.City);

        return _mapper.Map<WeatherSummaryVm>(filteredForecast, opt =>
        {
            opt.Items["Unit"] = TemperatureHelper.GetUnitEnum(unit);
        });
    }
    private static long GetLongFromString(string cityLongString)
    {
        if (long.TryParse(cityLongString, out var value))
        {
            return value;
        }

        throw new ArgumentException($"The value {cityLongString} is not a valid number");
    }
}
