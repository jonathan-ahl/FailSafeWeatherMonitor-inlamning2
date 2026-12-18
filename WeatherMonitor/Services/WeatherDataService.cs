using WeatherMonitor.Data;
using WeatherMonitor.Models;

namespace WeatherMonitor.Services;

// Alla metoder som läser och sparar i databasen.
public class WeatherDataService
{
    private readonly WeatherDbContext _db;

    public WeatherDataService(WeatherDbContext db)
    {
        _db = db;
    }

    // Sparar mätningen om den inte redan finns. Returnerar false om det var en dubblett.
    public bool SaveIfNew(WeatherDataPoint point)
    {
        bool exists = _db.WeatherDataPoints
            .Any(w => w.StationName == point.StationName && w.Timestamp == point.Timestamp);

        if (exists)
            return false;

        _db.WeatherDataPoints.Add(point);
        _db.SaveChanges();
        return true;
    }

    public List<string> GetStations()
    {
        return _db.WeatherDataPoints
            .Select(w => w.StationName)
            .Distinct()
            .OrderBy(name => name)
            .ToList();
    }

    public List<WeatherDataPoint> GetMeasurements(string stationName)
    {
        return _db.WeatherDataPoints
            .Where(w => w.StationName == stationName)
            .OrderBy(w => w.Timestamp)
            .ToList();
    }
}
