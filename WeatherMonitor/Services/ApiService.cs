using System.Globalization;
using System.Text.Json;
using Spectre.Console;
using WeatherMonitor.Models;

namespace WeatherMonitor.Services;

public class ApiService
{
    private const string Url =
        "https://api.open-meteo.com/v1/forecast?latitude=57.6832&longitude=11.9511&hourly=temperature_2m,relative_humidity_2m";

    private readonly WeatherDataService _dataService;

    public ApiService(WeatherDataService dataService)
    {
        _dataService = dataService;
    }

    public void FetchAndSave()
    {
        try
        {
            using var client = new HttpClient();
            string json = client.GetStringAsync(Url).Result;

            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement hourly = doc.RootElement.GetProperty("hourly");
            JsonElement times = hourly.GetProperty("time");
            JsonElement temperatures = hourly.GetProperty("temperature_2m");
            JsonElement humidities = hourly.GetProperty("relative_humidity_2m");

            // API:et ger en lista med alla timmar i UTC och letar upp vilken timma det är just nu.
            string currentHour = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:00", CultureInfo.InvariantCulture);

            int index = -1;
            for (int i = 0; i < times.GetArrayLength(); i++)
            {
                if (times[i].GetString() == currentHour)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                AnsiConsole.MarkupLine("[red]Hittade ingen mätning för aktuell timme i svaret.[/]");
                return;
            }

            var point = new WeatherDataPoint
            {
                StationName = "Goteborg_OpenMeteo",
                Timestamp = DateTime.ParseExact(currentHour, "yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture),
                Temperature = temperatures[index].GetDouble(),
                Humidity = humidities[index].GetDouble(),
                DataSource = "API"
            };

            bool saved = _dataService.SaveIfNew(point);

            var table = new Table().Border(TableBorder.Rounded);
            table.AddColumn("Mätstation");
            table.AddColumn("Tid (UTC)");
            table.AddColumn("Temperatur");
            table.AddColumn("Luftfuktighet");
            table.AddRow(point.StationName,
                point.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                $"{point.Temperature} °C",
                $"{point.Humidity} %");
            AnsiConsole.Write(table);

            if (saved)
                AnsiConsole.MarkupLine("[green]Mätningen sparades i databasen.[/]");
            else
                AnsiConsole.MarkupLine("[yellow]Mätningen för den här timmen fanns redan och sparades inte igen.[/]");
        }
        catch (Exception ex)
        {
            // Om internet eller servern är nere / API:et inte svarar
            string message = ex.InnerException?.Message ?? ex.Message;
            AnsiConsole.MarkupLine($"[red]Kunde inte hämta data från API:et: {Markup.Escape(message)}[/]");
        }
    }
}
