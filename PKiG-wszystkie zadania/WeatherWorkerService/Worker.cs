using Newtonsoft.Json;
using WeatherWorkerService.Data;
using WeatherWorkerService.Mappers;
using WeatherWorkerService.Models;

namespace WeatherWorkerService;

public class Worker(ILogger<Worker> logger, ApplicationDbContext dbContext, IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var cities = new[] { "Warszawa", "Chełm", "Lublin" };
        using var httpClient = new HttpClient();
        var apiKey = configuration["OpenWeather:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogError("Brak klucza OpenWeather:ApiKey.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var city in cities)
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(city)}&appid={apiKey}&units=metric&lang=pl";

                try
                {
                    var response = await httpClient.GetAsync(url, stoppingToken);
                    response.EnsureSuccessStatusCode();
                    var content = await response.Content.ReadAsStringAsync(stoppingToken);
                    var weatherData = JsonConvert.DeserializeObject<WeatherData>(content);

                    if (weatherData is null)
                    {
                        logger.LogWarning("Nie udało się odczytać danych pogodowych dla miasta {City}.", city);
                        continue;
                    }

                    var weather = WeatherMapper.Map(weatherData);
                    dbContext.Weather.Add(weather);
                    await dbContext.SaveChangesAsync(stoppingToken);
                    dbContext.ChangeTracker.Clear();
                    logger.LogInformation("{Now}: Zapisano pogodę dla miasta {City} o {RecordedAt}.", DateTime.Now, weather.City, weather.RecordedAt);
                }
                catch (HttpRequestException ex)
                {
                    logger.LogError(ex, "Błąd przy próbie pobrania pogody dla miasta {City}.", city);
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
