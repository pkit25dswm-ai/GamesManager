using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Services;

/// <summary>
/// Core application service managing game library CRUD operations, domain workflows,
/// and summary statistics.
/// </summary>
public sealed class GameLibraryService
{
    private readonly IRepository<Game> _repository;
    private readonly GameFactory _factory;
    private readonly IActivityLogger? _logger;

    /// <summary>
    /// Initializes a new <see cref="GameLibraryService"/>.
    /// </summary>
    public GameLibraryService(
        IRepository<Game> repository,
        GameFactory factory,
        IActivityLogger? logger = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _logger = logger;
    }

    /// <summary>
    /// Creates and adds a new digital game to the library.
    /// </summary>
    public DigitalGame AddDigitalGame(
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        string storefront,
        double fileSizeGb,
        bool hasDrm = true,
        double playTimeHours = 0,
        CompletionStatus status = CompletionStatus.NotStarted)
    {
        var game = _factory.CreateDigitalGame(
            title, genre, platform, releaseYear, rating, price,
            storefront, fileSizeGb, hasDrm, playTimeHours, status);

        _repository.Add(game);
        _logger?.LogInfo($"Added DigitalGame [{game.Id}] '{game.Title}'.");
        return game;
    }

    /// <summary>
    /// Creates and adds a new physical game to the library.
    /// </summary>
    public PhysicalGame AddPhysicalGame(
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        PhysicalCondition condition,
        bool includesOriginalCase,
        string storageLocation,
        double playTimeHours = 0,
        CompletionStatus status = CompletionStatus.NotStarted)
    {
        var game = _factory.CreatePhysicalGame(
            title, genre, platform, releaseYear, rating, price,
            condition, includesOriginalCase, storageLocation, playTimeHours, status);

        _repository.Add(game);
        _logger?.LogInfo($"Added PhysicalGame [{game.Id}] '{game.Title}'.");
        return game;
    }

    /// <summary>
    /// Retrieves a game by its ID, or null if not found.
    /// </summary>
    public Game? GetGameById(string id) => _repository.GetById(id);

    /// <summary>
    /// Returns all games currently stored in the library.
    /// </summary>
    public IReadOnlyList<Game> GetAllGames() => _repository.GetAll();

    /// <summary>
    /// Updates core details of an existing game.
    /// </summary>
    public bool UpdateGameDetails(
        string id,
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price)
    {
        var existing = _repository.GetById(id);
        if (existing is null)
        {
            _logger?.LogWarning($"Update failed: Game ID '{id}' not found.");
            return false;
        }

        existing.Title = title;
        existing.Genre = genre;
        existing.Platform = platform;
        existing.ReleaseYear = releaseYear;
        existing.Rating = rating;
        existing.Price = price;

        bool updated = _repository.Update(existing);
        if (updated)
        {
            _logger?.LogInfo($"Updated Game [{existing.Id}] '{existing.Title}'.");
        }

        return updated;
    }

    /// <summary>
    /// Deletes a game by its ID.
    /// </summary>
    public bool DeleteGame(string id)
    {
        bool deleted = _repository.Delete(id);
        if (deleted)
        {
            _logger?.LogInfo($"Deleted Game [{id}].");
        }
        else
        {
            _logger?.LogWarning($"Delete failed: Game ID '{id}' not found.");
        }

        return deleted;
    }

    /// <summary>
    /// Logs additional playtime hours on a game.
    /// </summary>
    public bool LogPlaytime(string id, double hours)
    {
        var game = _repository.GetById(id);
        if (game is null)
        {
            _logger?.LogWarning($"LogPlaytime failed: Game ID '{id}' not found.");
            return false;
        }

        game.LogPlaytime(hours);
        _repository.Update(game);
        _logger?.LogInfo($"Logged {hours:F1}h on Game [{game.Id}] '{game.Title}'.");
        return true;
    }

    /// <summary>
    /// Marks a game as completed.
    /// </summary>
    public bool MarkGameCompleted(string id)
    {
        var game = _repository.GetById(id);
        if (game is null)
        {
            _logger?.LogWarning($"MarkCompleted failed: Game ID '{id}' not found.");
            return false;
        }

        game.MarkCompleted();
        _repository.Update(game);
        _logger?.LogInfo($"Marked Game [{game.Id}] '{game.Title}' as Completed.");
        return true;
    }

    /// <summary>
    /// Computes aggregated statistics across all games in the library.
    /// </summary>
    public LibraryStatistics GetStatistics()
    {
        var games = _repository.GetAll();
        if (games.Count == 0)
        {
            return new LibraryStatistics(0, 0, 0, 0, 0, 0, 0m, 0m);
        }

        int digitalCount = games.Count(g => g is DigitalGame);
        int physicalCount = games.Count(g => g is PhysicalGame);
        int completedCount = games.Count(g => g.Status == CompletionStatus.Completed);
        double totalHours = Math.Round(games.Sum(g => g.PlayTimeHours), 2);
        double avgRating = Math.Round(games.Average(g => g.Rating), 2);
        decimal totalPurchase = Math.Round(games.Sum(g => g.Price), 2);
        decimal totalEstimated = Math.Round(games.Sum(g => g.CalculateEstimatedValue()), 2);

        return new LibraryStatistics(
            games.Count,
            digitalCount,
            physicalCount,
            completedCount,
            totalHours,
            avgRating,
            totalPurchase,
            totalEstimated);
    }
}
