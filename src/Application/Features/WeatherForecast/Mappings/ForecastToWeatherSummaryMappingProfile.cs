using AutoMapper;
using Framna.Application.Features.WeatherForecast.Shared;
using Framna.Domain.Entities;

namespace Framna.Application.Features.WeatherForecast.Mappings;

public class ForecastToWeatherSummaryMappingProfile : Profile
{
    public ForecastToWeatherSummaryMappingProfile()
    {
        CreateMap<Forecast, WeatherSummaryVm>()
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Details));
    }
}
