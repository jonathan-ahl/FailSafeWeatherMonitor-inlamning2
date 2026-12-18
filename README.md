# FailSafe WeatherMonitor

Inlämningsuppgift 2 i Databashantering SQL. En konsolapp i C# som läser in väderdata från en CSV-fil och från Open-Meteos API och sparar den i en databas med EF Core Code First. Jag har siktat på G.

## Köra programmet

Öppna WeatherMonitor.slnx i Visual Studio och kör med F5. Anslutningssträngen ligger i appsettings.json och går mot (localdb)\MSSQLLocalDB. Databasen skapas från migrationerna när programmet startar, men det går också att köra Update-Database i Package Manager Console.

## Vad den gör

Importera från fil: läser weather_data.csv, kollar varje rad med TryParse och rimlighetskontroller och sparar de som är okej. Trasiga rader skrivs till bad_data.log, som skrivs över vid varje import. Med den medföljande filen blir det 186 importerade och 14 förkastade rader. Loggfilen hamnar i bin/Debug/net11.0.

Hämta från API: hämtar temperatur och luftfuktighet i Göteborg för aktuell timme från Open-Meteo. Tiden är i UTC eftersom det är vad API:et svarar med.

Visa statistik: visar alla stationer, man väljer en och får se dess mätningar sorterade på tid och högsta, lägsta och medeltemperatur.

## Validering och dubbletter

En rad förkastas om den inte har fyra fält, om stationsnamnet är tomt, om datum eller tal inte går att läsa eller om värdena är orimliga (t.ex. 999.9 grader). Talen läses med InvariantCulture så att bara punkt räknas som decimaltecken.

Innan något sparas kollar programmet om samma station redan har en mätning med samma tid. Det finns också ett UNIQUE-index på StationName och Timestamp. Filimporten och API-anropet ligger i try-catch så att programmet inte kraschar om filen saknas eller nätet ligger nere.