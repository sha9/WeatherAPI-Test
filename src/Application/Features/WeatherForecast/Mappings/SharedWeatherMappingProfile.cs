using AutoMapper;
using Framna.Application.Common.Constants;
using Framna.Application.Common.Helpers;
using Framna.Application.Features.WeatherForecast.Shared;
using Framna.Domain.Entities;

namespace Framna.Application.Features.WeatherForecast.Mappings;

public class SharedWeatherMappingProfile : Profile
{
    public SharedWeatherMappingProfile()
    {
        CreateMap<ForecastItem, ForecastItemVm>()
            .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.TimeOfForecastedData))
            .ForMember(dest => dest.Temperature, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                return GetStringTemperature(context, src.Temperature, src.Unit);
            }))
            .ForMember(dest => dest.TemperatureFeelsLike, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                return GetStringTemperature(context, src.TemperatureFeelsLike, src.Unit);
            }))
            .ForMember(dest => dest.TemperatureMin, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                return GetStringTemperature(context, src.TemperatureMin, src.Unit);
            }))
            .ForMember(dest => dest.TemperatureMax, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                return GetStringTemperature(context, src.TemperatureMax, src.Unit);
            }));

        CreateMap<Weather, WeatherVm>();

        CreateMap<City, CityVm>()
            .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Coordinates.Latitude))
            .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Coordinates.Longitude));
    }

    private static string GetStringTemperature(ResolutionContext context, double temperatureFieldValue, UnitEnum fromUnit)
    {
        var toUnit =
                   context.Items.TryGetValue("Unit", out object? unitObj) &&
                   unitObj is UnitEnum unitValue
                   ? unitValue
                   : UnitEnum.Celsius;

        var temperatureValue = TemperatureHelper.GetConvertedTemperature(temperatureFieldValue, fromUnit, toUnit);

        return TemperatureHelper.GetTemperatureWithSymbol(temperatureValue, toUnit);
    }
}
