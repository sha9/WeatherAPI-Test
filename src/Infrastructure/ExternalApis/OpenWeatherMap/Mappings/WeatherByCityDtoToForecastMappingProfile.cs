using AutoMapper;
using Framna.Domain.Entities;
using Framna.Domain.ValueObjects;
using Framna.Infrastructure.ExternalApis.OpenWeatherMap.Models;

namespace Framna.Infrastructure.ExternalApis.OpenWeatherMap.Mappings;

public class WeatherByCityDtoToForecastMappingProfile : Profile
{
    public WeatherByCityDtoToForecastMappingProfile()
    {
        CreateMap<WeatherByCityDto, Forecast>()
            .ConstructUsing((src, ctx) => new Forecast(
                ctx.Mapper.Map<List<ForecastItem>>(src.WeatherForecastItemDto),
                ctx.Mapper.Map<City>(src.CityDto)));

        CreateMap<CityDto, City>()
            .ConstructUsing(src => new City(
                src.Id,
                src.Name,
                src.Country,
                src.Population,
                src.Timezone.ToString(),
                DateTimeOffset.FromUnixTimeSeconds(src.Sunrise).UtcDateTime,
                DateTimeOffset.FromUnixTimeSeconds(src.Sunset).UtcDateTime,
                new Coordinates(src.CoordinatesDto.Lon, src.CoordinatesDto.Lat)));

        CreateMap<WeatherDto, Weather>()
            .ConstructUsing(src => new Weather(
                src.Id,
                src.Main,
                src.Description,
                src.Icon));

        CreateMap<WeatherForecastItemDto, ForecastItem>()
            .ConstructUsing((src, context) =>
            {
                var unit =
                     context.Items.TryGetValue("Unit", out object? unitObj) &&
                   unitObj is UnitEnum unitValue
                   ? unitValue
                   : UnitEnum.Kelvin;

                return new ForecastItem(
                DateTimeOffset.FromUnixTimeSeconds(src.Dt).UtcDateTime,
                unit,
                src.Main.Temp,
                src.Main.FeelsLike,
                src.Main.TempMin,
                src.Main.TempMax,
                (int) src.Main.Humidity,
                (int) src.Clouds.All,
                src.Wind.Speed,
                (int) src.Wind.Deg,
                src.Wind.Gust ?? 0,
                src.Rain?.The3H ?? 0,
                src.Snow?.The3H ?? 0,
                context.Mapper.Map<List<Weather>>(src.WeatherDto),
                src.Sys.Pod == "d" ? "Day" : "Night"
                );
            });
    }
}
