using GamesLibrary.Algorithms;
using GamesLibrary.Models;
using GamesLibrary.Persistence;
using GamesLibrary.Services;
using GamesLibrary.UI;

string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
string jsonPath = Path.Combine(dataDirectory, "games.json");
string logPath = Path.Combine(dataDirectory, "activity.log");
string csvPath = Path.Combine(dataDirectory, "games_report.csv");

var logger = new TxtActivityLogger(logPath);
var persistence = new JsonGamePersistenceService(logger);
var csvExporter = new CsvReportExporter(logger);

var repository = new InMemoryGameRepository();
var idGenerator = new IdGenerator();

// Auto-load persisted games on startup and sync ID generator
List<Game> loadedGames = persistence.Load(jsonPath);
repository.ReplaceAll(loadedGames);
idGenerator.SyncWithExisting(loadedGames.Select(g => g.Id));

var factory = new GameFactory(idGenerator);
var libraryService = new GameLibraryService(repository, factory, logger);

// Seed 6 realistic sample games on first launch when no saved data file exists
if (!File.Exists(jsonPath))
{
    SampleDataSeeder.SeedIfEmpty(libraryService, persistence, jsonPath);
}

var manualSort = new ManualMergeSortStrategy<Game>();
var builtInSort = new BuiltInSortStrategy<Game>();
var searchService = new GameSearchService(manualSort);

var validator = new InputValidator();
var menu = new ConsoleMenu(
    libraryService,
    validator,
    Console.Out,
    searchService,
    manualSort,
    builtInSort,
    persistence,
    logger,
    csvExporter,
    jsonPath,
    csvPath);

logger.LogInfo("Application started.");
menu.Run();
logger.LogInfo("Application exited cleanly.");
