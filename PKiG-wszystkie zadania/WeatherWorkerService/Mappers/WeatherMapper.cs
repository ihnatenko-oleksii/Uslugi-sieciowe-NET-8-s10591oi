using WeatherWorkerService.Models;

namespace WeatherWorkerService.Mappers;

public static class WeatherMapper
{
    public static Weather Map(WeatherData weatherData)
    {
        var currentWeather = weatherData.Weather.FirstOrDefault();
        var recordedAt = weatherData.Dt > 0
            ? DateTimeOffset.FromUnixTimeSeconds(weatherData.Dt).UtcDateTime
            : DateTime.UtcNow;

        return new Weather
        {
            City = weatherData.Name,
            Country = weatherData.Sys.Country,
            OpenWeatherId = weatherData.OpenWeatherId,
            RecordedAt = recordedAt,
            Temperature = weatherData.Main.Temp,
            FeelsLike = weatherData.Main.FeelsLike,
            TemperatureMin = weatherData.Main.TempMin,
            TemperatureMax = weatherData.Main.TempMax,
            Pressure = weatherData.Main.Pressure,
            Humidity = weatherData.Main.Humidity,
            WindSpeed = weatherData.Wind.Speed,
            Condition = currentWeather?.Main ?? string.Empty,
            Description = currentWeather?.Description ?? string.Empty
        };
    }
}
