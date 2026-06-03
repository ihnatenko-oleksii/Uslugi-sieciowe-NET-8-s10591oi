using Newtonsoft.Json;

namespace WeatherWorkerService.Models;

public class WeatherData
{
    [JsonProperty("coord")]
    public CoordData Coord { get; set; } = new();

    [JsonProperty("weather")]
    public List<WeatherDescriptionData> Weather { get; set; } = [];

    [JsonProperty("base")]
    public string Base { get; set; } = string.Empty;

    [JsonProperty("main")]
    public MainData Main { get; set; } = new();

    [JsonProperty("visibility")]
    public int Visibility { get; set; }

    [JsonProperty("wind")]
    public WindData Wind { get; set; } = new();

    [JsonProperty("clouds")]
    public CloudsData Clouds { get; set; } = new();

    [JsonProperty("dt")]
    public long Dt { get; set; }

    [JsonProperty("sys")]
    public SysData Sys { get; set; } = new();

    [JsonProperty("timezone")]
    public int Timezone { get; set; }

    [JsonProperty("id")]
    public long OpenWeatherId { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("cod")]
    public int Cod { get; set; }
}

public class CoordData
{
    [JsonProperty("lon")]
    public double Lon { get; set; }

    [JsonProperty("lat")]
    public double Lat { get; set; }
}

public class WeatherDescriptionData
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("main")]
    public string Main { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("icon")]
    public string Icon { get; set; } = string.Empty;
}

public class MainData
{
    [JsonProperty("temp")]
    public double Temp { get; set; }

    [JsonProperty("feels_like")]
    public double FeelsLike { get; set; }

    [JsonProperty("temp_min")]
    public double TempMin { get; set; }

    [JsonProperty("temp_max")]
    public double TempMax { get; set; }

    [JsonProperty("pressure")]
    public int Pressure { get; set; }

    [JsonProperty("humidity")]
    public int Humidity { get; set; }
}

public class WindData
{
    [JsonProperty("speed")]
    public double Speed { get; set; }

    [JsonProperty("deg")]
    public int Deg { get; set; }
}

public class CloudsData
{
    [JsonProperty("all")]
    public int All { get; set; }
}

public class SysData
{
    [JsonProperty("type")]
    public int Type { get; set; }

    [JsonProperty("id")]
    public long Id { get; set; }

    [JsonProperty("country")]
    public string Country { get; set; } = string.Empty;

    [JsonProperty("sunrise")]
    public long Sunrise { get; set; }

    [JsonProperty("sunset")]
    public long Sunset { get; set; }
}
