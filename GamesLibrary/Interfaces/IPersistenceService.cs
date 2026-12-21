namespace GamesLibrary.Interfaces;

/// <summary>
/// Contract for persistent storage (save/load) of domain entities.
/// </summary>
/// <typeparam name="T">Entity type to persist.</typeparam>
public interface IPersistenceService<T>
{
    /// <summary>
    /// Saves the collection of items to the specified file path.
    /// </summary>
    void Save(IEnumerable<T> items, string filePath);

    /// <summary>
    /// Loads items from the specified file path, returning an empty list if missing or recovered.
    /// </summary>
    List<T> Load(string filePath);
}
