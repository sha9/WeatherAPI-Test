namespace Framna.Domain.Entities;

public class Weather(long id, string name, string description, string icon)
{
    // TODO: null checks
    public long Id { get; } = id;
    public string Name { get; } = name;
    public string Description { get; } = description;
    public string Icon { get; } = icon;
}