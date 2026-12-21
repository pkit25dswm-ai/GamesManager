namespace GamesLibrary.Interfaces;

/// <summary>
/// Contract for recording and reading application activity logs.
/// </summary>
public interface IActivityLogger
{
    /// <summary>
    /// Logs an informational message.
    /// </summary>
    void LogInfo(string message);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    void LogWarning(string message);

    /// <summary>
    /// Logs an error message and optional exception details.
    /// </summary>
    void LogError(string message, Exception? exception = null);

    /// <summary>
    /// Reads all recorded log lines.
    /// </summary>
    IReadOnlyList<string> ReadLogs();
}
