using System.Text.Json;
using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Persistence;

/// <summary>
/// JSON persistence service for <see cref="Game"/> entities with polymorphic serialization
/// and automatic recovery from missing or corrupted JSON files.
/// </summary>
public sealed class JsonGamePersistenceService : IPersistenceService<Game>
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly IActivityLogger? _logger;

    /// <summary>
    /// Initializes a new <see cref="JsonGamePersistenceService"/>.
    /// </summary>
    public JsonGamePersistenceService(IActivityLogger? logger = null)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public void Save(IEnumerable<Game> items, string filePath)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<Game> snapshot = [.. items];
        string json = JsonSerializer.Serialize(snapshot, SerializerOptions);
        File.WriteAllText(filePath, json);

        _logger?.LogInfo($"Saved {snapshot.Count} game(s) to '{filePath}'.");
    }

    /// <inheritdoc />
    public List<Game> Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            _logger?.LogInfo($"Persistence file '{filePath}' not found. Starting with an empty library.");
            return [];
        }

        try
        {
            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                _logger?.LogWarning($"Persistence file '{filePath}' is empty. Starting with an empty library.");
                return [];
            }

            List<Game>? loaded = JsonSerializer.Deserialize<List<Game>>(json, SerializerOptions);
            List<Game> result = loaded ?? [];
            _logger?.LogInfo($"Loaded {result.Count} game(s) from '{filePath}'.");
            return result;
        }
        catch (JsonException ex)
        {
            BackupCorruptedFile(filePath, ex);
            return [];
        }
        catch (IOException ex)
        {
            _logger?.LogError($"I/O error while reading '{filePath}'.", ex);
            return [];
        }
    }

    private void BackupCorruptedFile(string filePath, Exception ex)
    {
        string backupPath = $"{filePath}.corrupted.{DateTime.UtcNow:yyyyMMddHHmmss}.bak";
        try
        {
            File.Copy(filePath, backupPath, overwrite: true);
            _logger?.LogError(
                $"Corrupted JSON detected in '{filePath}'. Backed up to '{backupPath}' and recovered with empty library.",
                ex);
        }
        catch (IOException backupEx)
        {
            _logger?.LogError($"Corrupted JSON in '{filePath}' and backup failed.", backupEx);
        }
    }
}
