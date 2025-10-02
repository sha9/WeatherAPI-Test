namespace Framna.Application.Common.Exceptions;

public class CityNotFoundException : Exception
{
    public CityNotFoundException(long cityId) : base($"City with id {cityId} was not found")
    {
    }
}
