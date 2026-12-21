namespace GamesLibrary.Interfaces;

/// <summary>
/// Contract for searching collections using linear and binary search algorithms.
/// </summary>
/// <typeparam name="T">Type of items to search.</typeparam>
public interface ISearchService<T>
{
    /// <summary>
    /// Performs a linear search returning all items matching the predicate.
    /// </summary>
    List<T> LinearSearch(IEnumerable<T> items, Func<T, bool> predicate);

    /// <summary>
    /// Performs a binary search on a pre-sorted list using a comparison delegate
    /// that returns &lt; 0 if item &lt; target, 0 if equal, and &gt; 0 if item &gt; target.
    /// </summary>
    T? BinarySearch(IReadOnlyList<T> sortedItems, Func<T, int> compareToTarget);
}
