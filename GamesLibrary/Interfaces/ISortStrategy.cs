namespace GamesLibrary.Interfaces;

/// <summary>
/// Strategy Pattern contract for sorting algorithms.
/// </summary>
/// <typeparam name="T">Type of items to sort.</typeparam>
public interface ISortStrategy<T>
{
    /// <summary>
    /// Human-readable name of the sorting algorithm (e.g., "Manual Merge Sort").
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Returns a new sorted list without mutating the source sequence.
    /// </summary>
    List<T> Sort(IEnumerable<T> items, Comparison<T> comparison);
}
