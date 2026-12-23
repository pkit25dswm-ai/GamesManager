namespace GamesLibrary.Services;

/// <summary>
/// Generates sequential, human-readable game identifiers (e.g., GM-001, GM-002).
/// </summary>
public sealed class IdGenerator
{
    private int _counter;

    /// <summary>
    /// Initializes a new <see cref="IdGenerator"/> starting at 0 (first ID is GM-001).
    /// </summary>
    public IdGenerator(int initialCounter = 0)
    {
        if (initialCounter < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCounter), "Initial counter cannot be negative.");
        }

        _counter = initialCounter;
    }

    /// <summary>
    /// Returns the next sequential ID in the format GM-XXX.
    /// </summary>
    public string NextId()
    {
        _counter++;
        return $"GM-{_counter:D3}";
    }

    /// <summary>
    /// Advances the internal counter past the highest numeric suffix found in existing IDs.
    /// Prevents ID collisions after loading persisted games.
    /// </summary>
    public void SyncWithExisting(IEnumerable<string> existingIds)
    {
        ArgumentNullException.ThrowIfNull(existingIds);

        foreach (string id in existingIds)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            if (id.StartsWith("GM-", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(id.AsSpan(3), out int numericPart) &&
                numericPart > _counter)
            {
                _counter = numericPart;
            }
        }
    }
}
