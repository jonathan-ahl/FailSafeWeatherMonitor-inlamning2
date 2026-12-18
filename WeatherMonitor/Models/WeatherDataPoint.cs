using System.ComponentModel.DataAnnotations;

namespace WeatherMonitor.Models;

public class WeatherDataPoint
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string StationName { get; set; } = null!;

    public DateTime Timestamp { get; set; }

    public double Temperature { get; set; }

    public double Humidity { get; set; }

    // "CSV-File" eller "API"
    [Required, MaxLength(20)]
    public string DataSource { get; set; } = null!;
}
