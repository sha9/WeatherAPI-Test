namespace Framna.Domain.ValueObjects;

public readonly struct Coordinates(double longitude, double latitude)
{
    public double Longitude { get; } = longitude;
    public double Latitude { get; } = latitude;
}