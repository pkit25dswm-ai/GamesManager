using System.Text.Json.Serialization;
using GamesLibrary.Interfaces;

namespace GamesLibrary.Models;

/// <summary>
/// Abstract base class representing a video game in the library.
/// Demonstrates encapsulation, abstraction, and polymorphism.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(DigitalGame), "digital")]
[JsonDerivedType(typeof(PhysicalGame), "physical")]
public abstract class Game : IGameEntity
{
    private string _title = string.Empty;
    private int _releaseYear;
    private double _rating;
    private decimal _price;
    private double _playTimeHours;

    /// <summary>
    /// Initializes a new instance of <see cref="Game"/> with validated domain values.
    /// </summary>
    protected Game(
        string id,
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        double playTimeHours = 0,
        CompletionStatus status = CompletionStatus.NotStarted,
        DateTime? dateAdded = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Game ID cannot be empty.", nameof(id));
        }

        Id = id.Trim();
        Title = title;
        Genre = genre;
        Platform = platform;
        ReleaseYear = releaseYear;
        Rating = rating;
        Price = price;
        PlayTimeHours = playTimeHours;
        Status = status;
        DateAdded = dateAdded ?? DateTime.UtcNow;
    }

    /// <inheritdoc />
    public string Id { get; init; }

    /// <inheritdoc />
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Game title cannot be empty.", nameof(value));
            }

            _title = value.Trim();
        }
    }

    /// <summary>
    /// Primary genre of the game.
    /// </summary>
    public GameGenre Genre { get; set; }

    /// <summary>
    /// Target hardware platform.
    /// </summary>
    public GamePlatform Platform { get; set; }

    /// <summary>
    /// Release year (1970 to next calendar year).
    /// </summary>
    public int ReleaseYear
    {
        get => _releaseYear;
        set
        {
            int maxYear = DateTime.UtcNow.Year + 1;
            if (value < 1970 || value > maxYear)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    $"Release year must be between 1970 and {maxYear}.");
            }

            _releaseYear = value;
        }
    }

    /// <summary>
    /// User/critic rating from 0.0 to 10.0.
    /// </summary>
    public double Rating
    {
        get => _rating;
        set
        {
            if (value < 0.0 || value > 10.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Rating must be between 0.0 and 10.0.");
            }

            _rating = Math.Round(value, 2);
        }
    }

    /// <summary>
    /// Original purchase price (must be non-negative).
    /// </summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Price cannot be negative.");
            }

            _price = Math.Round(value, 2);
        }
    }

    /// <summary>
    /// Total hours played (must be non-negative).
    /// </summary>
    public double PlayTimeHours
    {
        get => _playTimeHours;
        set
        {
            if (value < 0.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Playtime hours cannot be negative.");
            }

            _playTimeHours = Math.Round(value, 2);
        }
    }

    /// <summary>
    /// Current completion status.
    /// </summary>
    public CompletionStatus Status { get; set; }

    /// <inheritdoc />
    public DateTime DateAdded { get; init; }

    /// <summary>
    /// Identifies the format of the game (e.g., Digital or Physical).
    /// </summary>
    public abstract string FormatType { get; }

    /// <summary>
    /// Calculates the estimated current resale/library value based on game format.
    /// </summary>
    public abstract decimal CalculateEstimatedValue();

    /// <summary>
    /// Returns format-specific details for display.
    /// </summary>
    public abstract string GetFormatDetails();

    /// <summary>
    /// Adds play hours to the game and transitions NotStarted games to Playing.
    /// </summary>
    public void LogPlaytime(double hours)
    {
        if (hours <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hours),
                "Logged playtime must be greater than zero.");
        }

        PlayTimeHours += hours;
        if (Status == CompletionStatus.NotStarted)
        {
            Status = CompletionStatus.Playing;
        }
    }

    /// <summary>
    /// Marks the game as completed.
    /// </summary>
    public void MarkCompleted()
    {
        Status = CompletionStatus.Completed;
    }

    /// <inheritdoc />
    public virtual string GetSummary()
    {
        return $"[{Id}] {Title} ({ReleaseYear}) | {FormatType} | {Genre} | {Platform} | " +
               $"Rating: {Rating:F1}/10 | {PlayTimeHours:F1}h | {Status} | Est. Value: ${CalculateEstimatedValue():F2}";
    }

    /// <inheritdoc />
    public override string ToString() => GetSummary();
}
