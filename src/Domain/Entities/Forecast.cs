namespace Framna.Domain.Entities;

public class Forecast(List<ForecastItem> details, City city)
{
    public List<ForecastItem> Details { get; } = details;
    public City City { get; } = city ?? throw new ArgumentNullException(nameof(city));
}
