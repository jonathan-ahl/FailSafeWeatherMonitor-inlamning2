using Spectre.Console;

namespace WeatherMonitor.Services;

public class StatisticsService
{
    private readonly WeatherDataService _dataService;

    public StatisticsService(WeatherDataService dataService)
    {
        _dataService = dataService;
    }

    public void ShowStatistics()
    {
        List<string> stations = _dataService.GetStations();

        if (stations.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Det finns ingen data än. Importera från fil eller hämta från API:et först.[/]");
            return;
        }

        // 1. Alla unika mätstationer
        var stationTable = new Table().Border(TableBorder.Rounded);
        stationTable.AddColumn("Mätstation");
        foreach (string station in stations)
        {
            stationTable.AddRow(Markup.Escape(station));
        }
        AnsiConsole.Write(stationTable);

        // 2. Användaren väljer en mätstation
        string selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Välj en mätstation:")
                // Byter färgen på spectre console i denna menyn också till nått mer lättläsligt för mig.
                .HighlightStyle(new Style(Color.Aqua))
                .AddChoices(stations));

        var measurements = _dataService.GetMeasurements(selected);

        var table = new Table().Border(TableBorder.Rounded).Title($"Mätningar för {Markup.Escape(selected)}");
        table.AddColumn("Tidpunkt");
        table.AddColumn(new TableColumn("Temperatur (°C)").RightAligned());
        table.AddColumn(new TableColumn("Luftfuktighet (%)").RightAligned());
        table.AddColumn("Källa");

        foreach (var m in measurements)
        {
            table.AddRow(
                m.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                m.Temperature.ToString("0.0"),
                m.Humidity.ToString("0.0"),
                m.DataSource);
        }
        AnsiConsole.Write(table);

        // 3. Högsta, lägsta och genomsnittilg temperatur
        var statsTable = new Table().Border(TableBorder.Rounded).Title("Temperatur");
        statsTable.AddColumn("[red]Högsta[/]");
        statsTable.AddColumn("[blue]Lägsta[/]");
        statsTable.AddColumn("[green]Medel[/]");
        statsTable.AddRow(
            $"{measurements.Max(m => m.Temperature):0.0} °C",
            $"{measurements.Min(m => m.Temperature):0.0} °C",
            $"{measurements.Average(m => m.Temperature):0.0} °C");
        AnsiConsole.Write(statsTable);
    }
}
