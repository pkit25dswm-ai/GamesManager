using System.Text.Json.Serialization;

namespace GamesLibrary.Models;

/// <summary>
/// Represents a physical disc or cartridge game copy.
/// </summary>
public sealed class PhysicalGame : Game
{
    private string _storageLocation = string.Empty;

    /// <summary>
    /// Initializes a new <see cref="PhysicalGame"/> instance.
    /// </summary>
    public PhysicalGame(
        string id,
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
        CompletionStatus status = CompletionStatus.NotStarted,
        DateTime? dateAdded = null)
        : base(id, title, genre, platform, releaseYear, rating, price, playTimeHours, status, dateAdded)
    {
        Condition = condition;
        IncludesOriginalCase = includesOriginalCase;
        StorageLocation = storageLocation;
    }

    [JsonConstructor]
    private PhysicalGame(
        string id,
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        PhysicalCondition condition,
        bool includesOriginalCase,
        string storageLocation,
        double playTimeHours,
        CompletionStatus status,
        DateTime dateAdded)
        : this(id, title, genre, platform, releaseYear, rating, price, condition, includesOriginalCase, storageLocation, playTimeHours, status, dateAdded == default ? null : dateAdded)
    {
    }

    /// <summary>
    /// Physical condition of the disc/cartridge.
    /// </summary>
    public PhysicalCondition Condition { get; set; }

    /// <summary>
    /// Indicates whether the original box/manual is included.
    /// </summary>
    public bool IncludesOriginalCase { get; set; }

    /// <summary>
    /// Physical shelf or cabinet location.
    /// </summary>
    public string StorageLocation
    {
        get => _storageLocation;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Storage location cannot be empty.", nameof(value));
            }

            _storageLocation = value.Trim();
        }
    }

    /// <inheritdoc />
    public override string FormatType => "Physical";

    /// <summary>
    /// Physical copies retain higher collector/resale value based on condition and original case.
    /// </summary>
    public override decimal CalculateEstimatedValue()
    {
        decimal baseMultiplier = Condition switch
        {
            PhysicalCondition.Sealed => 1.10m,
            PhysicalCondition.Mint => 0.85m,
            PhysicalCondition.Good => 0.65m,
            PhysicalCondition.Fair => 0.45m,
            _ => 0.50m
        };

        if (IncludesOriginalCase && Condition != PhysicalCondition.Sealed)
        {
            baseMultiplier += 0.10m;
        }

        return Math.Round(Price * baseMultiplier, 2);
    }

    /// <inheritdoc />
    public override string GetFormatDetails()
    {
        string caseLabel = IncludesOriginalCase ? "Original Case" : "Loose";
        return $"Condition: {Condition} | {caseLabel} | Location: {StorageLocation}";
    }

    /// <inheritdoc />
    public override string GetSummary()
    {
        return $"{base.GetSummary()} | {GetFormatDetails()}";
    }
}
