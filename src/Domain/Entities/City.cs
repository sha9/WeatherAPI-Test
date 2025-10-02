using Framna.Domain.ValueObjects;

namespace Framna.Domain.Entities;

public class City
{
    public long Id { get; }
    public string Name { get; }
    public string Country {  get; }
    public long Population { get; }
    public string TimeZone { get; }
    public DateTime SunRise { get; }
    public DateTime SunSet {  get; }
    public Coordinates Coordinates { get; }

    public City(long id, string name, string country, long population, string timeZone, DateTime sunRise, DateTime sunSet, Coordinates coordinates)
    {

        if(id == 0) throw new ArgumentNullException(nameof(id));
        if(string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
        if(string.IsNullOrWhiteSpace(country)) throw new ArgumentNullException(nameof(country));

        Id = id;
        Name = name;
        Country = country;
        Population = population;
        TimeZone = timeZone;
        SunRise = sunRise;
        SunSet = sunSet;
        Coordinates = coordinates;
    }
}