using Framna.Domain.Entities;

namespace Framna.Application.Common.Helpers;

public static class TemperatureHelper
{
    public static UnitEnum GetUnitEnum(string unit)
    {
        return Enum.TryParse<UnitEnum>(unit, true, out var result) ? result : UnitEnum.Kelvin;
    }

    public static double GetKelvinToCelsius(double kelvin)
    {
        return kelvin - 273.15;
    }

    public static double GetKelvinToFahrenheit(double kelvin)
    {
        return (kelvin - 273.15) * 9 / 5 + 32;
    }

    public static double GetCelsiusToKelvin(double celsius)
    {
        return celsius + 273.15;
    }

    public static double GetCelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9 / 5) + 32;
    }

    public static double GetFahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }

    public static double GetFahrenheitToKelvin(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9 + 273.15;
    }

    public static double GetConvertedTemperature(double temperature, UnitEnum fromUnit, UnitEnum toUnit) 
    {
        if(fromUnit == UnitEnum.Kelvin)
        {
            if (toUnit == UnitEnum.Kelvin) return temperature;
            if (toUnit == UnitEnum.Celsius) return GetKelvinToCelsius(temperature);
            if (toUnit == UnitEnum.Fahrenheit) return GetKelvinToFahrenheit(temperature);
        }

        if (fromUnit == UnitEnum.Celsius)
        {
            if (toUnit == UnitEnum.Celsius) return temperature;
            if (toUnit == UnitEnum.Kelvin) return GetCelsiusToKelvin(temperature);
            if (toUnit == UnitEnum.Fahrenheit) return GetCelsiusToFahrenheit(temperature);        
        }

        if (fromUnit == UnitEnum.Fahrenheit)
        {
            if (toUnit == UnitEnum.Fahrenheit) return temperature;
            if (toUnit == UnitEnum.Kelvin) return GetFahrenheitToKelvin(temperature);
            if (toUnit == UnitEnum.Celsius) return GetFahrenheitToCelsius(temperature);
        }

        return 0;
    }

    public static string GetTemperatureWithSymbol(double temperature, UnitEnum unit)
    {
        var roundedTemperature = Math.Round(temperature);
        return unit switch
        {
            UnitEnum.Kelvin => $"{roundedTemperature}°K",
            UnitEnum.Fahrenheit => $"{roundedTemperature}°F",
            UnitEnum.Celsius => $"{roundedTemperature}°C",
            _ => string.Empty
        };
    }
}
