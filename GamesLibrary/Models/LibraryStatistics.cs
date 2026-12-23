namespace GamesLibrary.Models;

/// <summary>
/// Aggregated statistics for the user's games library.
/// </summary>
public sealed record LibraryStatistics(
    int TotalGames,
    int DigitalCount,
    int PhysicalCount,
    int CompletedCount,
    double TotalPlayTimeHours,
    double AverageRating,
    decimal TotalPurchaseValue,
    decimal TotalEstimatedValue);
