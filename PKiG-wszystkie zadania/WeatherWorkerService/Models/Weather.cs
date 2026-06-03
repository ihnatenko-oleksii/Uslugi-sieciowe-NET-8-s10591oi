namespace WeatherWorkerService.Models;

public class Weather
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public long OpenWeatherId { get; set; }
    public DateTime RecordedAt { get; set; }
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public double TemperatureMin { get; set; }
    public double TemperatureMax { get; set; }
    public int Pressure { get; set; }
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
