using GamesLibrary.Models;
using GamesLibrary.Persistence;

namespace GamesLibrary.Tests;

public class Day6PersistenceAndIoTests : IDisposable
{
    private readonly string _tempDir;

    public Day6PersistenceAndIoTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"GamesLibraryTests_{Guid.NewGuid():N}");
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
    public void JsonPersistence_SaveAndLoad_RoundTripsPolymorphicGames()
    {
        string jsonPath = Path.Combine(_tempDir, "games.json");
        string logPath = Path.Combine(_tempDir, "activity.log");
        var logger = new TxtActivityLogger(logPath);
        var persistence = new JsonGamePersistenceService(logger);

        List<Game> original =
        [
            new DigitalGame("GM-001", "Hades II", GameGenre.Indie, GamePlatform.PC, 2024, 9.4, 29.99m, "Steam", 12.5, hasDrm: false),
            new PhysicalGame("GM-002", "Elden Ring", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.8, 59.99m, PhysicalCondition.Mint, true, "Shelf A")
        ];

        persistence.Save(original, jsonPath);
        List<Game> loaded = persistence.Load(jsonPath);

        Assert.Equal(2, loaded.Count);
        var digital = Assert.IsType<DigitalGame>(loaded[0]);
        var physical = Assert.IsType<PhysicalGame>(loaded[1]);
        Assert.Equal("Steam", digital.Storefront);
        Assert.Equal("Shelf A", physical.StorageLocation);
    }

    [Fact]
    public void JsonPersistence_MissingFile_ReturnsEmptyList()
    {
        string missingPath = Path.Combine(_tempDir, "does_not_exist.json");
        var persistence = new JsonGamePersistenceService();

        var loaded = persistence.Load(missingPath);

        Assert.Empty(loaded);
    }

    [Fact]
    public void JsonPersistence_CorruptedFile_CreatesBackupLogsErrorAndReturnsEmptyList()
    {
        string jsonPath = Path.Combine(_tempDir, "corrupted.json");
        string logPath = Path.Combine(_tempDir, "activity.log");
        File.WriteAllText(jsonPath, "{ invalid json [");

        var logger = new TxtActivityLogger(logPath);
        var persistence = new JsonGamePersistenceService(logger);

        var loaded = persistence.Load(jsonPath);

        Assert.Empty(loaded);
        Assert.NotEmpty(Directory.GetFiles(_tempDir, "corrupted.json.corrupted.*.bak"));
        var logs = logger.ReadLogs();
        Assert.Contains(logs, l => l.Contains("[ERROR]") && l.Contains("Corrupted JSON"));
    }

    [Fact]
    public void TxtActivityLogger_LogsInfoWarningError_AndReadsBackLines()
    {
        string logPath = Path.Combine(_tempDir, "logs", "app.log");
        var logger = new TxtActivityLogger(logPath);

        logger.LogInfo("Library loaded");
        logger.LogWarning("Missing ID");
        logger.LogError("Save failed", new InvalidOperationException("Disk full"));

        var lines = logger.ReadLogs();
        Assert.Equal(3, lines.Count);
        Assert.Contains("[INFO] Library loaded", lines[0]);
        Assert.Contains("[WARN] Missing ID", lines[1]);
        Assert.Contains("[ERROR] Save failed", lines[2]);
        Assert.Contains("InvalidOperationException: Disk full", lines[2]);
    }

    [Fact]
    public void CsvReportExporter_ExportsValidEscapedCsv()
    {
        string csvPath = Path.Combine(_tempDir, "report.csv");
        var exporter = new CsvReportExporter();

        List<Game> games =
        [
            new DigitalGame("GM-001", "Zelda, Tears of the Kingdom", GameGenre.Adventure, GamePlatform.NintendoSwitch, 2023, 9.7, 69.99m, "eShop", 16.0)
        ];

        int exportedCount = exporter.ExportGames(games, csvPath);
        string[] lines = File.ReadAllLines(csvPath);

        Assert.Equal(1, exportedCount);
        Assert.Equal(2, lines.Length);
        Assert.StartsWith("Id,Title,FormatType,", lines[0]);
        Assert.Contains("\"Zelda, Tears of the Kingdom\"", lines[1]);
    }
}
