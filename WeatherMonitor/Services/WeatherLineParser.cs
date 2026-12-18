using System.Globalization;
using WeatherMonitor.Models;

namespace WeatherMonitor.Services;

public static class WeatherLineParser
{
    // Försöker göra om en rad från filen till en WeatherDataPoint.
    // Returnerar false om raden är trasig på något sätt.
    public static bool TryParseLine(string line, out WeatherDataPoint? point)
    {
        point = null;

        if (string.IsNullOrWhiteSpace(line))
            return false;

        // Filen är tabbseparerad: StationName, Timestamp, Temperature, Humidity
        string[] parts = line.Split('\t');
        if (parts.Length != 4)
            return false;

        string station = parts[0].Trim();
        if (string.IsNullOrEmpty(station))
            return false;

        if (!DateTime.TryParseExact(parts[1].Trim(), "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
            return false;

        // InvariantCulture gör att bara punkt fungerar som decimaltecken, annars läser datorn med svenska inställningar.
        if (!double.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double temperature))
            return false;

        if (!double.TryParse(parts[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double humidity))
            return false;

        // Orimliga värden som 999.9 grader räknas som fel.
        if (temperature < -60 || temperature > 60)
            return false;

        if (humidity < 0 || humidity > 100)
            return false;

        point = new WeatherDataPoint
        {
            StationName = station,
            Timestamp = timestamp,
            Temperature = temperature,
            Humidity = humidity,
            DataSource = "CSV-File"
        };
        return true;
    }
}
