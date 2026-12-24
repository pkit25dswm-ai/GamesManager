using GamesLibrary.Models;
using GamesLibrary.Services;

namespace GamesLibrary.UI;

/// <summary>
/// Interactive console menu driving the Games Library Management System.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly GameLibraryService _libraryService;
    private readonly InputValidator _validator;
    private readonly TextWriter _output;

    /// <summary>
    /// Initializes a new <see cref="ConsoleMenu"/> with its required services.
    /// </summary>
    public ConsoleMenu(
        GameLibraryService libraryService,
        InputValidator? validator = null,
        TextWriter? output = null)
    {
        _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
        _output = output ?? Console.Out;
        _validator = validator ?? new InputValidator(Console.In, _output);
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
            int choice = _validator.ReadIntInRange("Choose an option", 0, 9);
            _output.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1:
                        HandleAddDigitalGame();
                        break;
                    case 2:
                        HandleAddPhysicalGame();
                        break;
                    case 3:
                        HandleViewAllGames();
                        break;
                    case 4:
                        HandleViewGameById();
                        break;
                    case 5:
                        HandleUpdateGame();
                        break;
                    case 6:
                        HandleLogPlaytime();
                        break;
                    case 7:
                        HandleMarkCompleted();
                        break;
                    case 8:
                        HandleDeleteGame();
                        break;
                    case 9:
                        HandleViewStatistics();
                        break;
                    case 0:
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
        _output.WriteLine();
        _output.WriteLine("------------------------ MAIN MENU -------------------------");
        _output.WriteLine("  1. Add Digital Game");
        _output.WriteLine("  2. Add Physical Game");
        _output.WriteLine("  3. View All Games");
        _output.WriteLine("  4. View Game Details by ID");
        _output.WriteLine("  5. Update Game Details");
        _output.WriteLine("  6. Log Playtime");
        _output.WriteLine("  7. Mark Game as Completed");
        _output.WriteLine("  8. Delete Game");
        _output.WriteLine("  9. View Library Statistics");
        _output.WriteLine("  0. Exit");
        _output.WriteLine("------------------------------------------------------------");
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

        foreach (var game in games)
        {
            _output.WriteLine($"  {game.GetSummary()}");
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
}
