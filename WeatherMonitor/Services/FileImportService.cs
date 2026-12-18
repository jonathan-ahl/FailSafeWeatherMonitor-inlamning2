using Spectre.Console;

namespace WeatherMonitor.Services;

public class FileImportService
{
    private const string LogFile = "bad_data.log";
    private readonly WeatherDataService _dataService;

    public FileImportService(WeatherDataService dataService)
    {
        _dataService = dataService;
    }

    public void Import(string filePath)
    {
        if (!File.Exists(filePath))
        {
            AnsiConsole.MarkupLine($"[red]Hittar inte filen {Markup.Escape(filePath)}[/]");
            return;
        }

        int imported = 0;
        int rejected = 0;
        int duplicates = 0;
        var badLines = new List<string>();

        try
        {
            // Skip(1) hoppar över rubrikraden
            foreach (string line in File.ReadLines(filePath).Skip(1))
            {
                if (!WeatherLineParser.TryParseLine(line, out var point) || point == null)
                {
                    rejected++;
                    badLines.Add(line);
                    continue;
                }

                if (_dataService.SaveIfNew(point))
                    imported++;
                else
                    duplicates++;
            }

            // WriteAllLines skriver över filen, så bara senaste importens fel finns kvar
            File.WriteAllLines(LogFile, badLines);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Något gick fel vid importen: {Markup.Escape(ex.Message)}[/]");
            return;
        }

        AnsiConsole.MarkupLine($"[green]{imported} rader importerade[/], [red]{rejected} rader förkastade på grund av fel[/]");
        if (duplicates > 0)
            AnsiConsole.MarkupLine($"[yellow]{duplicates} rader fanns redan i databasen och hoppades över[/]");
        AnsiConsole.MarkupLine($"[grey]Trasiga rader har sparats i {Markup.Escape(Path.GetFullPath(LogFile))}[/]");
    }
}
