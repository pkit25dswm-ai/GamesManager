using GamesLibrary.Algorithms;
using GamesLibrary.Interfaces;
using GamesLibrary.Models;
using GamesLibrary.Persistence;
using GamesLibrary.Services;

namespace GamesLibrary.UI;

/// <summary>
/// Interactive console menu driving the Games Library Management System.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly GameLibraryService _libraryService;
    private readonly GameSearchService _searchService;
    private readonly ISortStrategy<Game> _manualSortStrategy;
    private readonly ISortStrategy<Game> _builtInSortStrategy;
    private readonly IPersistenceService<Game>? _persistenceService;
    private readonly IActivityLogger? _logger;
    private readonly CsvReportExporter? _csvExporter;
    private readonly string _dataFilePath;
    private readonly string _csvExportPath;
    private readonly InputValidator _validator;
    private readonly TextWriter _output;

    /// <summary>
    /// Initializes a new <see cref="ConsoleMenu"/> with its required services.
    /// </summary>
    public ConsoleMenu(
        GameLibraryService libraryService,
        InputValidator? validator = null,
        TextWriter? output = null,
        GameSearchService? searchService = null,
        ISortStrategy<Game>? manualSortStrategy = null,
        ISortStrategy<Game>? builtInSortStrategy = null,
        IPersistenceService<Game>? persistenceService = null,
        IActivityLogger? logger = null,
        CsvReportExporter? csvExporter = null,
        string? dataFilePath = null,
        string? csvExportPath = null)
    {
        _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
        _output = output ?? Console.Out;
        _validator = validator ?? new InputValidator(Console.In, _output);
        _manualSortStrategy = manualSortStrategy ?? new ManualMergeSortStrategy<Game>();
        _builtInSortStrategy = builtInSortStrategy ?? new BuiltInSortStrategy<Game>();
        _searchService = searchService ?? new GameSearchService(_manualSortStrategy);
        _persistenceService = persistenceService;
        _logger = logger;
        _csvExporter = csvExporter;
        _dataFilePath = dataFilePath ?? Path.Combine("Data", "games.json");
        _csvExportPath = csvExportPath ?? Path.Combine("Data", "games_report.csv");
    }

    /// <summary>
    /// Runs the main interactive menu loop until the user chooses Exit (0).
    /// </summary>
    public void Run()
    {
        AppBanner.Show(_output);

        bool running = true;
        while (running)
        {
            PrintMainMenu();
            int choice = _validator.ReadIntInRange("Choose an option", 0, 14);
            _output.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1:
                        HandleAddDigitalGame();
                        AutoSaveIfEnabled();
                        break;
                    case 2:
                        HandleAddPhysicalGame();
                        AutoSaveIfEnabled();
                        break;
                    case 3:
                        HandleViewAllGames();
                        break;
                    case 4:
                        HandleViewGameById();
                        break;
                    case 5:
                        HandleUpdateGame();
                        AutoSaveIfEnabled();
                        break;
                    case 6:
                        HandleLogPlaytime();
                        AutoSaveIfEnabled();
                        break;
                    case 7:
                        HandleMarkCompleted();
                        AutoSaveIfEnabled();
                        break;
                    case 8:
                        HandleDeleteGame();
                        AutoSaveIfEnabled();
                        break;
                    case 9:
                        HandleViewStatistics();
                        break;
                    case 10:
                        HandleSearchGames();
                        break;
                    case 11:
                        HandleSortGames();
                        break;
                    case 12:
                        HandleSaveJson();
                        break;
                    case 13:
                        HandleExportCsv();
                        break;
                    case 14:
                        HandleViewLogs();
                        break;
                    case 0:
                        AutoSaveIfEnabled();
                        running = false;
                        _output.WriteLine("Thank you for using Games Library Management System. Goodbye!");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                _output.WriteLine($"  [Error] {ex.Message}");
            }
        }
    }

    private void PrintMainMenu()
    {
        int count = _libraryService.GetAllGames().Count;
        _output.WriteLine();
        _output.WriteLine("================================================================================");
        _output.WriteLine($"  MAIN MENU  |  Games in Library: {count,-42}");
        _output.WriteLine("================================================================================");
        _output.WriteLine("  [Library CRUD & Workflows]             [Search, Sort & Files]");
        _output.WriteLine("   1. Add Digital Game                   10. Search Games (Linear / Binary)");
        _output.WriteLine("   2. Add Physical Game                  11. Sort Games (Merge Sort / Built-in)");
        _output.WriteLine("   3. View All Games                     12. Save Library to JSON");
        _output.WriteLine("   4. View Game Details by ID            13. Export Catalog to CSV");
        _output.WriteLine("   5. Update Game Details                14. View Activity Logs");
        _output.WriteLine("   6. Log Playtime                        0. Save & Exit");
        _output.WriteLine("   7. Mark Game as Completed");
        _output.WriteLine("   8. Delete Game");
        _output.WriteLine("   9. View Library Statistics");
        _output.WriteLine("--------------------------------------------------------------------------------");
    }

    private void HandleAddDigitalGame()
    {
        _output.WriteLine("--- Add Digital Game ---");
        string title = _validator.ReadNonEmptyString("Title");
        var genre = _validator.ReadEnum<GameGenre>("Genre");
        var platform = _validator.ReadEnum<GamePlatform>("Platform");
        int year = _validator.ReadIntInRange("Release Year", 1970, DateTime.UtcNow.Year + 1);
        double rating = _validator.ReadDoubleInRange("Rating", 0.0, 10.0);
        decimal price = _validator.ReadDecimalMin("Purchase Price ($)", 0m);
        string storefront = _validator.ReadNonEmptyString("Storefront (e.g., Steam, Epic)");
        double fileSizeGb = _validator.ReadDoubleInRange("File Size (GB)", 0.0, 1000.0);
        bool hasDrm = _validator.ReadYesNo("Has DRM?");

        var created = _libraryService.AddDigitalGame(
            title, genre, platform, year, rating, price, storefront, fileSizeGb, hasDrm);

        _output.WriteLine($"  [+] Added: {created.GetSummary()}");
    }

    private void HandleAddPhysicalGame()
    {
        _output.WriteLine("--- Add Physical Game ---");
        string title = _validator.ReadNonEmptyString("Title");
        var genre = _validator.ReadEnum<GameGenre>("Genre");
        var platform = _validator.ReadEnum<GamePlatform>("Platform");
        int year = _validator.ReadIntInRange("Release Year", 1970, DateTime.UtcNow.Year + 1);
        double rating = _validator.ReadDoubleInRange("Rating", 0.0, 10.0);
        decimal price = _validator.ReadDecimalMin("Purchase Price ($)", 0m);
        var condition = _validator.ReadEnum<PhysicalCondition>("Physical Condition");
        bool hasCase = _validator.ReadYesNo("Includes original case?");
        string location = _validator.ReadNonEmptyString("Storage Location (e.g., Shelf A)");

        var created = _libraryService.AddPhysicalGame(
            title, genre, platform, year, rating, price, condition, hasCase, location);

        _output.WriteLine($"  [+] Added: {created.GetSummary()}");
    }

    private void HandleViewAllGames()
    {
        var games = _libraryService.GetAllGames();
        _output.WriteLine($"--- Library Catalog ({games.Count} games) ---");
        if (games.Count == 0)
        {
            _output.WriteLine("  (Your library is currently empty.)");
            return;
        }

        PrintGamesTable(games);
    }

    private void PrintGamesTable(IReadOnlyList<Game> games)
    {
        _output.WriteLine("  ID     | Title                      | Format   | Genre     | Platform       | Year | Rating | Hours  | Status    | Est.Val");
        _output.WriteLine("  -------+----------------------------+----------+-----------+----------------+------+--------+--------+-----------+--------");
        foreach (var g in games)
        {
            string title = g.Title.Length > 26 ? g.Title[..23] + "..." : g.Title;
            _output.WriteLine(
                $"  {g.Id,-6} | {title,-26} | {g.FormatType,-8} | {g.Genre,-9} | {g.Platform,-14} | {g.ReleaseYear,4} | {g.Rating,6:F1} | {g.PlayTimeHours,5:F1}h | {g.Status,-9} | ${g.CalculateEstimatedValue(),6:F2}");
        }
    }

    private void HandleViewGameById()
    {
        string id = _validator.ReadNonEmptyString("Enter Game ID (e.g., GM-001)");
        var game = _libraryService.GetGameById(id);
        if (game is null)
        {
            _output.WriteLine($"  [!] Game '{id}' was not found.");
            return;
        }

        _output.WriteLine($"  {game.GetSummary()}");
    }

    private void HandleUpdateGame()
    {
        string id = _validator.ReadNonEmptyString("Enter Game ID to update");
        if (_libraryService.GetGameById(id) is null)
        {
            _output.WriteLine($"  [!] Game '{id}' was not found.");
            return;
        }

        string title = _validator.ReadNonEmptyString("New Title");
        var genre = _validator.ReadEnum<GameGenre>("New Genre");
        var platform = _validator.ReadEnum<GamePlatform>("New Platform");
        int year = _validator.ReadIntInRange("New Release Year", 1970, DateTime.UtcNow.Year + 1);
        double rating = _validator.ReadDoubleInRange("New Rating", 0.0, 10.0);
        decimal price = _validator.ReadDecimalMin("New Purchase Price ($)", 0m);

        bool updated = _libraryService.UpdateGameDetails(id, title, genre, platform, year, rating, price);
        _output.WriteLine(updated ? "  [+] Game updated successfully." : "  [!] Update failed.");
    }

    private void HandleLogPlaytime()
    {
        string id = _validator.ReadNonEmptyString("Enter Game ID");
        double hours = _validator.ReadDoubleInRange("Hours played", 0.1, 1000.0);

        bool ok = _libraryService.LogPlaytime(id, hours);
        _output.WriteLine(ok ? $"  [+] Logged {hours:F1}h for '{id}'." : $"  [!] Game '{id}' was not found.");
    }

    private void HandleMarkCompleted()
    {
        string id = _validator.ReadNonEmptyString("Enter Game ID to mark completed");
        bool ok = _libraryService.MarkGameCompleted(id);
        _output.WriteLine(ok ? $"  [+] '{id}' marked as Completed." : $"  [!] Game '{id}' was not found.");
    }

    private void HandleDeleteGame()
    {
        string id = _validator.ReadNonEmptyString("Enter Game ID to delete");
        bool confirm = _validator.ReadYesNo($"Are you sure you want to delete '{id}'?");
        if (!confirm)
        {
            _output.WriteLine("  [-] Deletion cancelled.");
            return;
        }

        bool deleted = _libraryService.DeleteGame(id);
        _output.WriteLine(deleted ? $"  [+] Deleted '{id}'." : $"  [!] Game '{id}' was not found.");
    }

    private void HandleViewStatistics()
    {
        var stats = _libraryService.GetStatistics();
        _output.WriteLine("--- Library Statistics ---");
        _output.WriteLine($"  Total Games          : {stats.TotalGames}");
        _output.WriteLine($"  Digital / Physical   : {stats.DigitalCount} / {stats.PhysicalCount}");
        _output.WriteLine($"  Completed Games      : {stats.CompletedCount}");
        _output.WriteLine($"  Total Playtime       : {stats.TotalPlayTimeHours:F1} hrs");
        _output.WriteLine($"  Average Rating       : {stats.AverageRating:F2} / 10");
        _output.WriteLine($"  Total Purchase Value : ${stats.TotalPurchaseValue:F2}");
        _output.WriteLine($"  Total Est. Value     : ${stats.TotalEstimatedValue:F2}");
    }

    private void HandleSearchGames()
    {
        var games = _libraryService.GetAllGames();
        if (games.Count == 0)
        {
            _output.WriteLine("  (Your library is currently empty.)");
            return;
        }

        _output.WriteLine("--- Search Games ---");
        _output.WriteLine("  1. Linear Search by Title Keyword");
        _output.WriteLine("  2. Linear Search by Genre");
        _output.WriteLine("  3. Binary Search by Exact Title");
        int mode = _validator.ReadIntInRange("Select search mode", 1, 3);

        if (mode == 1)
        {
            string keyword = _validator.ReadNonEmptyString("Enter title keyword");
            var matches = _searchService.SearchByTitleContains(games, keyword);
            PrintSearchResults(matches);
        }
        else if (mode == 2)
        {
            var genre = _validator.ReadEnum<GameGenre>("Select Genre");
            var matches = _searchService.SearchByGenre(games, genre);
            PrintSearchResults(matches);
        }
        else
        {
            string exactTitle = _validator.ReadNonEmptyString("Enter exact game title");
            var match = _searchService.BinarySearchByExactTitle(games, exactTitle);
            if (match is null)
            {
                _output.WriteLine($"  [!] No exact match found for '{exactTitle}'.");
            }
            else
            {
                _output.WriteLine($"  [+] Match: {match.GetSummary()}");
            }
        }
    }

    private void PrintSearchResults(IReadOnlyList<Game> matches)
    {
        _output.WriteLine($"--- Search Results ({matches.Count}) ---");
        if (matches.Count == 0)
        {
            _output.WriteLine("  (No matching games found.)");
            return;
        }

        foreach (var game in matches)
        {
            _output.WriteLine($"  {game.GetSummary()}");
        }
    }

    private void HandleSortGames()
    {
        var games = _libraryService.GetAllGames();
        if (games.Count == 0)
        {
            _output.WriteLine("  (Your library is currently empty.)");
            return;
        }

        _output.WriteLine("--- Sort Games (Strategy Pattern) ---");
        _output.WriteLine($"  1. {_manualSortStrategy.Name}");
        _output.WriteLine($"  2. {_builtInSortStrategy.Name}");
        int strategyChoice = _validator.ReadIntInRange("Select sort strategy", 1, 2);
        ISortStrategy<Game> strategy = strategyChoice == 1 ? _manualSortStrategy : _builtInSortStrategy;

        _output.WriteLine("Sort by:");
        _output.WriteLine("  1. Title (A-Z)");
        _output.WriteLine("  2. Rating (High-Low)");
        _output.WriteLine("  3. Release Year (Newest-Oldest)");
        _output.WriteLine("  4. Price (Low-High)");
        int fieldChoice = _validator.ReadIntInRange("Select sort field", 1, 4);

        Comparison<Game> comparison = fieldChoice switch
        {
            1 => (a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase),
            2 => (a, b) => b.Rating.CompareTo(a.Rating),
            3 => (a, b) => b.ReleaseYear.CompareTo(a.ReleaseYear),
            4 => (a, b) => a.Price.CompareTo(b.Price),
            _ => (a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase)
        };

        var sorted = strategy.Sort(games, comparison);
        _output.WriteLine($"--- Sorted Catalog ({strategy.Name}) ---");
        foreach (var game in sorted)
        {
            _output.WriteLine($"  {game.GetSummary()}");
        }
    }

    private void AutoSaveIfEnabled()
    {
        if (_persistenceService is null)
        {
            return;
        }

        _persistenceService.Save(_libraryService.GetAllGames(), _dataFilePath);
    }

    private void HandleSaveJson()
    {
        if (_persistenceService is null)
        {
            _output.WriteLine("  [!] JSON persistence service is not configured.");
            return;
        }

        var games = _libraryService.GetAllGames();
        _persistenceService.Save(games, _dataFilePath);
        _output.WriteLine($"  [+] Saved {games.Count} game(s) to '{_dataFilePath}'.");
    }

    private void HandleExportCsv()
    {
        if (_csvExporter is null)
        {
            _output.WriteLine("  [!] CSV exporter is not configured.");
            return;
        }

        int count = _csvExporter.ExportGames(_libraryService.GetAllGames(), _csvExportPath);
        _output.WriteLine($"  [+] Exported {count} game(s) to '{_csvExportPath}'.");
    }

    private void HandleViewLogs()
    {
        if (_logger is null)
        {
            _output.WriteLine("  [!] Activity logger is not configured.");
            return;
        }

        var logs = _logger.ReadLogs();
        _output.WriteLine($"--- Activity Logs ({logs.Count} entries) ---");
        if (logs.Count == 0)
        {
            _output.WriteLine("  (No log entries recorded yet.)");
            return;
        }

        foreach (string line in logs.TakeLast(20))
        {
            _output.WriteLine($"  {line}");
        }
    }
}
