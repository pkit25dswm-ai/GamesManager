namespace GamesLibrary.Interfaces;

/// <summary>
/// Base contract for all domain entities stored in the games library.
/// </summary>
public interface IGameEntity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Display title of the game.
    /// </summary>
    string Title { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was added to the library.
    /// </summary>
    DateTime DateAdded { get; }

    /// <summary>
    /// Returns a formatted one-line summary of the entity.
    /// </summary>
    string GetSummary();
}
