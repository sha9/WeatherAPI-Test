using AutoMapper;
using Framna.Application.Common.Helpers;
using Framna.Application.Common.Interfaces;
using Framna.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;

public class GetWeatherByCityQuery : IRequest<GetWeatherByCityVm>
{
    public long CityId { get; init; } = 0;
}

public class GetWeatherByCityQueryHandler : IRequestHandler<GetWeatherByCityQuery, GetWeatherByCityVm>
{
    private readonly IOpenWeatherMapService _openWeatherMapService;
    private readonly IMapper _mapper;
    private readonly ILogger<GetWeatherByCityQueryHandler> _logger;
    private readonly ICacheService _cacheService;

    public GetWeatherByCityQueryHandler(IOpenWeatherMapService openWeatherMapService, IMapper mapper, ICacheService cacheService, ILogger<GetWeatherByCityQueryHandler> logger)
    {
        _openWeatherMapService = openWeatherMapService;
        _mapper = mapper;
        _cacheService = cacheService;
        _logger = logger;
    }
    public async Task<GetWeatherByCityVm> Handle(GetWeatherByCityQuery request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.CityId == 0) throw new ArgumentException("CityId is 0, cant proceed");

        try
        {
            var forecast = await ForecastHelper.GetForecast(request.CityId, _cacheService, _openWeatherMapService, cancellationToken);
            return _mapper.Map<GetWeatherByCityVm>(forecast, opt =>
            {
                opt.Items["Unit"] = UnitEnum.Celsius; // default unit value
            });
        }
        catch (Exception ex) 
        {
            _logger.LogError(ex, $"Error occured in {nameof(GetWeatherByCityQueryHandler)}");
            throw;
        }
    }
}

