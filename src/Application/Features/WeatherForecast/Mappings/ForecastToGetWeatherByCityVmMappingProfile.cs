using AutoMapper;
using Framna.Application.Features.WeatherForecast.Queries.GetWeatherByCity;
using Framna.Domain.Entities;

namespace Framna.Application.Features.WeatherForecast.Mappings;

public class ForecastToGetWeatherByCityVmMappingProfile : Profile
{
    public ForecastToGetWeatherByCityVmMappingProfile()
    {
        CreateMap<Forecast, GetWeatherByCityVm>()
            .ForMember(dest => dest.WeatherSummary, opt => opt.MapFrom(src => src));
    }
}
