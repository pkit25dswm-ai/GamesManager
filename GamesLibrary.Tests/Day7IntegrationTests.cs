using GamesLibrary.Algorithms;
using GamesLibrary.Models;
using GamesLibrary.Persistence;
using GamesLibrary.Services;
using GamesLibrary.UI;

namespace GamesLibrary.Tests;

public class Day7IntegrationTests : IDisposable
{
    private readonly string _tempDir;

    public Day7IntegrationTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"GamesLibraryIntegration_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void EndToEnd_PersistReloadSyncIdsSearchSortAndExport_WorksTogether()
    {
        string jsonPath = Path.Combine(_tempDir, "games.json");
        string logPath = Path.Combine(_tempDir, "activity.log");
        string csvPath = Path.Combine(_tempDir, "report.csv");

        // Session 1: Create games, log playtime, save to JSON
        var logger1 = new TxtActivityLogger(logPath);
        var persistence1 = new JsonGamePersistenceService(logger1);
        var repo1 = new InMemoryGameRepository();
        var service1 = new GameLibraryService(repo1, new GameFactory(new IdGenerator()), logger1);

        var g1 = service1.AddDigitalGame("Hades", GameGenre.Indie, GamePlatform.PC, 2020, 9.5, 24.99m, "Steam", 15.0);
        var g2 = service1.AddPhysicalGame("Elden Ring", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.8, 59.99m, PhysicalCondition.Mint, true, "Shelf A");
        service1.LogPlaytime(g1.Id, 20.0);
        service1.MarkGameCompleted(g1.Id);
        persistence1.Save(service1.GetAllGames(), jsonPath);

        // Session 2: Reload from JSON, sync IdGenerator, add another game, sort, search, export CSV
        var logger2 = new TxtActivityLogger(logPath);
        var persistence2 = new JsonGamePersistenceService(logger2);
        var loaded = persistence2.Load(jsonPath);

        var repo2 = new InMemoryGameRepository();
        repo2.ReplaceAll(loaded);

        var idGen2 = new IdGenerator();
        idGen2.SyncWithExisting(loaded.Select(g => g.Id));

        var service2 = new GameLibraryService(repo2, new GameFactory(idGen2), logger2);
        var g3 = service2.AddDigitalGame("Celeste", GameGenre.Indie, GamePlatform.NintendoSwitch, 2018, 9.6, 19.99m, "eShop", 1.2, hasDrm: false);

        Assert.Equal("GM-003", g3.Id);
        Assert.Equal(3, service2.GetAllGames().Count);

        var mergeSort = new ManualMergeSortStrategy<Game>();
        var sortedByTitle = mergeSort.Sort(
            service2.GetAllGames(),
            (a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase));

        Assert.Equal(["Celeste", "Elden Ring", "Hades"], sortedByTitle.Select(g => g.Title));

        var searchService = new GameSearchService(mergeSort);
        var found = searchService.BinarySearchByExactTitle(service2.GetAllGames(), "Elden Ring");
        Assert.NotNull(found);
        Assert.Equal(g2.Id, found.Id);

        var exporter = new CsvReportExporter(logger2);
        int exported = exporter.ExportGames(sortedByTitle, csvPath);
        Assert.Equal(3, exported);
        Assert.True(File.Exists(csvPath));
        Assert.True(logger2.ReadLogs().Count >= 6);
    }

    [Fact]
    public void ConsoleMenu_EndToEndScriptedSession_ExercisesSearchSortPersistenceAndLogs()
    {
        string jsonPath = Path.Combine(_tempDir, "menu_games.json");
        string logPath = Path.Combine(_tempDir, "menu_activity.log");
        string csvPath = Path.Combine(_tempDir, "menu_report.csv");

        string scriptedInput = string.Join("\n",
            "1", "Hades II", "8", "1", "2024", "9.4", "29.99", "Steam", "12.5", "n", // Add Digital
            "2", "Zelda TOTK", "2", "4", "2023", "9.7", "69.99", "2", "y", "Shelf 1", // Add Physical
            "10", "3", "Hades II", // Binary Search exact title
            "11", "1", "1",        // Manual Merge Sort by Title
            "12",                  // Save JSON
            "13",                  // Export CSV
            "14",                  // View Logs
            "0"                    // Exit
        ) + "\n";

        using var input = new StringReader(scriptedInput);
        using var output = new StringWriter();

        var logger = new TxtActivityLogger(logPath);
        var persistence = new JsonGamePersistenceService(logger);
        var exporter = new CsvReportExporter(logger);
        var repo = new InMemoryGameRepository();
        var service = new GameLibraryService(repo, new GameFactory(new IdGenerator()), logger);
        var manualSort = new ManualMergeSortStrategy<Game>();
        var builtInSort = new BuiltInSortStrategy<Game>();
        var searchService = new GameSearchService(manualSort);
        var validator = new InputValidator(input, output);

        var menu = new ConsoleMenu(
            service,
            validator,
            output,
            searchService,
            manualSort,
            builtInSort,
            persistence,
            logger,
            exporter,
            jsonPath,
            csvPath);

        menu.Run();

        string text = output.ToString();
        Assert.Contains("Match: [GM-001] Hades II", text);
        Assert.Contains("Sorted Catalog (Manual Merge Sort)", text);
        Assert.Contains("Saved 2 game(s)", text);
        Assert.Contains("Exported 2 game(s)", text);
        Assert.Contains("Activity Logs", text);
        Assert.True(File.Exists(jsonPath));
        Assert.True(File.Exists(csvPath));
        Assert.True(File.Exists(logPath));
    }

    [Fact]
    public void SampleDataSeeder_SeedsSixGamesWhenEmpty_AndSkipsWhenPopulated()
    {
        var repo = new InMemoryGameRepository();
        var service = new GameLibraryService(repo, new GameFactory(new IdGenerator()));

        int seededFirst = SampleDataSeeder.SeedIfEmpty(service);
        int seededSecond = SampleDataSeeder.SeedIfEmpty(service);

        Assert.Equal(6, seededFirst);
        Assert.Equal(0, seededSecond);
        Assert.Equal(6, service.GetAllGames().Count);
    }
}
