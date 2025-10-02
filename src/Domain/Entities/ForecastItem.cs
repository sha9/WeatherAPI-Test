namespace Framna.Domain.Entities;

public class ForecastItem
{
    public DateTime TimeOfForecastedData { get; }
    public UnitEnum Unit { get; }
    public double Temperature { get; }
    public double TemperatureFeelsLike { get; } 
    public double TemperatureMin { get; }
    public double TemperatureMax { get; } 
    public int HumidityPercentage { get; }
    public int CloudsPercentage { get; }
    public double WindSpeed { get; }
    public int WindDirectionInDegrees { get; }
    public double WindGust { get; }
    public double RainInMiliMeterLast3H { get; }
    public double SnowInMiliMeterLast3H { get; }
    public List<Weather> Weathers { get; }
    public string DayOrNight { get; }

    public ForecastItem(
        DateTime timeOfForecastedData,
        UnitEnum unit,
        double temperature,
        double temperatureFeelsLike,
        double temperatureMin,
        double temperatureMax,
        int humidityPercentage,
        int cloudsPercentage,
        double windSpeed,
        int windDirectionInDegrees,
        double windGust,
        double rainInMiliMeterLast3H,
        double snowInMiliMeterLast3H,
        List<Weather> weathers,
        string dayOrNight)
    {
        // TODO: Null checks
        TimeOfForecastedData = timeOfForecastedData;
        Unit = unit;
        Temperature = temperature;
        TemperatureFeelsLike = temperatureFeelsLike;
        TemperatureMin = temperatureMin;
        TemperatureMax = temperatureMax;
        HumidityPercentage = humidityPercentage;
        CloudsPercentage = cloudsPercentage;
        WindSpeed = windSpeed;
        WindDirectionInDegrees = windDirectionInDegrees;
        WindGust = windGust;
        RainInMiliMeterLast3H = rainInMiliMeterLast3H;
        SnowInMiliMeterLast3H = snowInMiliMeterLast3H;
        Weathers = weathers;
        DayOrNight = dayOrNight;
    }
}