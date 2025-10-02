using Framna.Application.Common.Constants;
using Framna.Application.Common.Interfaces;
using Framna.Domain.Entities;

namespace Framna.Application.Common.Helpers;

public static class ForecastHelper
{
    public async static Task<Forecast> GetForecast(long cityId, ICacheService cacheService, IOpenWeatherMapService openWeatherMapService, CancellationToken cancellationToken)
    {
        // check if exists in cache (in future also check whether data is too old)
        var cachedForecast = await cacheService.GetAsync<Forecast>($"{CacheKeys.Forecast}{cityId}", cancellationToken);

        // exists - map it to vm and respond with that or continue
        if (cachedForecast != null)
        {
            if (!CacheHelper.IsCachedForecastDataIsTooOld(cachedForecast))
            {
                return cachedForecast;
            }
        }

        // request data from open weather map
        var forecast = await openWeatherMapService.GetWeatherByCity(cityId, cancellationToken) ?? throw new Exception("Forecast was null and cant be processed");

        // cache it
        await cacheService.SetAsync($"{CacheKeys.Forecast}{cityId}", forecast, TimeSpan.FromHours(1));

        // map it to vm and respond
        return forecast;
    }
}
