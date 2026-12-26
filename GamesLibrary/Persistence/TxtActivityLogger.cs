using GamesLibrary.Interfaces;

namespace GamesLibrary.Persistence;

/// <summary>
/// Appends timestamped application activity entries to a plain-text (.txt) log file.
/// </summary>
public sealed class TxtActivityLogger : IActivityLogger
{
    private readonly string _logFilePath;
    private readonly object _syncLock = new();

    /// <summary>
    /// Initializes a new <see cref="TxtActivityLogger"/> targeting the specified file path.
    /// </summary>
    public TxtActivityLogger(string logFilePath)
    {
        if (string.IsNullOrWhiteSpace(logFilePath))
        {
            throw new ArgumentException("Log file path cannot be empty.", nameof(logFilePath));
        }

        _logFilePath = logFilePath;
    }

    /// <inheritdoc />
    public void LogInfo(string message) => WriteEntry("INFO", message);

    /// <inheritdoc />
    public void LogWarning(string message) => WriteEntry("WARN", message);

    /// <inheritdoc />
    public void LogError(string message, Exception? exception = null)
    {
        string fullMessage = exception is null
            ? message
            : $"{message} | Exception: {exception.GetType().Name}: {exception.Message}";
        WriteEntry("ERROR", fullMessage);
    }

    /// <inheritdoc />
    public IReadOnlyList<string> ReadLogs()
    {
        lock (_syncLock)
        {
            if (!File.Exists(_logFilePath))
            {
                return [];
            }

            return File.ReadAllLines(_logFilePath);
        }
    }

    private void WriteEntry(string level, string message)
    {
        string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        string line = $"[{timestamp} UTC] [{level}] {message}";

        lock (_syncLock)
        {
            string? directory = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.AppendAllText(_logFilePath, line + Environment.NewLine);
        }
    }
}
