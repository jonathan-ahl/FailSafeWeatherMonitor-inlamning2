using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using WeatherMonitor.Data;
using WeatherMonitor.Services;

using var db = new WeatherDbContext();

// Skapar databasen från migrationerna om den inte redan finns.
try
{
    db.Database.Migrate();
}
catch (Exception ex)
{
    AnsiConsole.MarkupLine($"[red]Kunde inte ansluta till databasen: {Markup.Escape(ex.Message)}[/]");
    return;
}

var dataService = new WeatherDataService(db);
var fileImportService = new FileImportService(dataService);
var apiService = new ApiService(dataService);
var statisticsService = new StatisticsService(dataService);

const string ImportChoice = "Importera historisk data från fil";
const string ApiChoice = "Hämta live-data från API";
const string StatsChoice = "Visa väderstatistik";
const string ExitChoice = "Avsluta";

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(new Rule("[yellow]FailSafe WeatherMonitor[/]"));

    string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Vad vill du göra? \nVälj med piltangenterna + Enter")
            // Byter färg från spectre consoles standard då jag hade svårt att läsa den mörkblåa.
            .HighlightStyle(new Style(Color.Aqua))  
            .AddChoices(ImportChoice, ApiChoice, StatsChoice, ExitChoice));

    if (choice == ExitChoice)
        break;

    switch (choice)
    {
        case ImportChoice:
            fileImportService.Import("weather_data.csv");
            break;
        case ApiChoice:
            apiService.FetchAndSave();
            break;
        case StatsChoice:
            statisticsService.ShowStatistics();
            break;
    }

    AnsiConsole.MarkupLine("\n[grey]Tryck på valfri tangent för att gå tillbaka till menyn...[/]");
    Console.ReadKey(true);
}
