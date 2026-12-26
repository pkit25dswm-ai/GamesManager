using System.Globalization;
using System.Text;
using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Persistence;

/// <summary>
/// Exports games library data to RFC-4180 compliant CSV files.
/// </summary>
public sealed class CsvReportExporter
{
    private readonly IActivityLogger? _logger;

    /// <summary>
    /// Initializes a new <see cref="CsvReportExporter"/>.
    /// </summary>
    public CsvReportExporter(IActivityLogger? logger = null)
    {
        _logger = logger;
    }

    /// <summary>
    /// Exports the provided games to a CSV file at <paramref name="filePath"/>.
    /// </summary>
    public int ExportGames(IEnumerable<Game> games, string filePath)
    {
        ArgumentNullException.ThrowIfNull(games);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("CSV file path cannot be empty.", nameof(filePath));
        }

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var sb = new StringBuilder();
        sb.AppendLine("Id,Title,FormatType,Genre,Platform,ReleaseYear,Rating,Price,PlayTimeHours,Status,EstimatedValue,Details,DateAddedUtc");

        int count = 0;
        foreach (var game in games)
        {
            sb.AppendLine(string.Join(",",
                EscapeCsv(game.Id),
                EscapeCsv(game.Title),
                EscapeCsv(game.FormatType),
                EscapeCsv(game.Genre.ToString()),
                EscapeCsv(game.Platform.ToString()),
                game.ReleaseYear.ToString(CultureInfo.InvariantCulture),
                game.Rating.ToString("F2", CultureInfo.InvariantCulture),
                game.Price.ToString("F2", CultureInfo.InvariantCulture),
                game.PlayTimeHours.ToString("F2", CultureInfo.InvariantCulture),
                EscapeCsv(game.Status.ToString()),
                game.CalculateEstimatedValue().ToString("F2", CultureInfo.InvariantCulture),
                EscapeCsv(game.GetFormatDetails()),
                EscapeCsv(game.DateAdded.ToString("O", CultureInfo.InvariantCulture))));
            count++;
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        _logger?.LogInfo($"Exported {count} game(s) to CSV '{filePath}'.");
        return count;
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        if (!mustQuote)
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
