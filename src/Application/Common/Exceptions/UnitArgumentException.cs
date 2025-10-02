namespace Framna.Application.Common.Exceptions;

public class UnitArgumentException : Exception
{
    public UnitArgumentException(string unit) : base($"unit with value '{unit}' is not valid, has to be 'Celsius', 'Fahrenheit' or 'Kelvin'")
    {
        
    }
}
