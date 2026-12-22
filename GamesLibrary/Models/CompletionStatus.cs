namespace GamesLibrary.Models;

/// <summary>
/// Tracks the player's progress status for a game.
/// </summary>
public enum CompletionStatus
{
    NotStarted = 1,
    Playing = 2,
    Completed = 3,
    OnHold = 4,
    Dropped = 5
}
