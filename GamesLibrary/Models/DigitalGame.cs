using System.Text.Json.Serialization;

namespace GamesLibrary.Models;

/// <summary>
/// Represents a digitally distributed video game license.
/// </summary>
public sealed class DigitalGame : Game
{
    private string _storefront = string.Empty;
    private double _fileSizeGb;

    /// <summary>
    /// Initializes a new <see cref="DigitalGame"/> instance.
    /// </summary>
    public DigitalGame(
        string id,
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
        CompletionStatus status = CompletionStatus.NotStarted,
        DateTime? dateAdded = null)
        : base(id, title, genre, platform, releaseYear, rating, price, playTimeHours, status, dateAdded)
    {
        Storefront = storefront;
        FileSizeGb = fileSizeGb;
        HasDrm = hasDrm;
    }

    [JsonConstructor]
    private DigitalGame(
        string id,
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        string storefront,
        double fileSizeGb,
        bool hasDrm,
        double playTimeHours,
        CompletionStatus status,
        DateTime dateAdded)
        : this(id, title, genre, platform, releaseYear, rating, price, storefront, fileSizeGb, hasDrm, playTimeHours, status, dateAdded == default ? null : dateAdded)
    {
    }

    /// <summary>
    /// Digital distribution storefront (e.g., Steam, Epic Games, PSN).
    /// </summary>
    public string Storefront
    {
        get => _storefront;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Storefront cannot be empty.", nameof(value));
            }

            _storefront = value.Trim();
        }
    }

    /// <summary>
    /// Download/install size in gigabytes.
    /// </summary>
    public double FileSizeGb
    {
        get => _fileSizeGb;
        set
        {
            if (value < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "File size cannot be negative.");
            }

            _fileSizeGb = Math.Round(value, 2);
        }
    }

    /// <summary>
    /// Indicates whether the digital copy requires DRM activation.
    /// </summary>
    public bool HasDrm { get; set; }

    /// <inheritdoc />
    public override string FormatType => "Digital";

    /// <summary>
    /// Digital copies retain lower resale/account value (40% of purchase price, or 50% if DRM-free).
    /// </summary>
    public override decimal CalculateEstimatedValue()
    {
        decimal multiplier = HasDrm ? 0.40m : 0.50m;
        return Math.Round(Price * multiplier, 2);
    }

    /// <inheritdoc />
    public override string GetFormatDetails()
    {
        string drmLabel = HasDrm ? "DRM" : "DRM-Free";
        return $"Store: {Storefront} | Size: {FileSizeGb:F1} GB | {drmLabel}";
    }

    /// <inheritdoc />
    public override string GetSummary()
    {
        return $"{base.GetSummary()} | {GetFormatDetails()}";
    }
}
