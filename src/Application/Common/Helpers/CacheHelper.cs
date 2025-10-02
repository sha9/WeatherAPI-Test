using Framna.Domain.Entities;

namespace Framna.Application.Common.Helpers;

public static class CacheHelper // TODO: should naming be changed ?
{
    public static bool IsCachedForecastDataIsTooOld(Forecast cachedForecast)
    {
        if (cachedForecast.Details == null || cachedForecast.Details.Count == 0)
            return true;

        // filtering out past data
        var forecastsDetailsPastDataFilteredOut = cachedForecast.Details.Where(x => x.TimeOfForecastedData >= DateTime.UtcNow).ToList();

        // has to cover at least 5 days
        var uniqueDays = forecastsDetailsPastDataFilteredOut.Select(x => x.TimeOfForecastedData.Date).Distinct().Count();

        return uniqueDays < 5;
    }
}
