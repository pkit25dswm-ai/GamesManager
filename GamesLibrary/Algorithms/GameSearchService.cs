using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Algorithms;

/// <summary>
/// Provides manual Linear Search (O(n)) and Binary Search (O(log n)) algorithms
/// over <see cref="Game"/> collections.
/// </summary>
public sealed class GameSearchService : ISearchService<Game>
{
    private readonly ISortStrategy<Game> _sortStrategy;

    /// <summary>
    /// Initializes a new <see cref="GameSearchService"/> using the given sort strategy
    /// (defaults to <see cref="ManualMergeSortStrategy{T}"/>) when pre-sorting for binary search.
    /// </summary>
    public GameSearchService(ISortStrategy<Game>? sortStrategy = null)
    {
        _sortStrategy = sortStrategy ?? new ManualMergeSortStrategy<Game>();
    }

    /// <inheritdoc />
    public List<Game> LinearSearch(IEnumerable<Game> items, Func<Game, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(predicate);

        var matches = new List<Game>();
        foreach (var item in items)
        {
            if (predicate(item))
            {
                matches.Add(item);
            }
        }

        return matches;
    }

    /// <inheritdoc />
    public Game? BinarySearch(IReadOnlyList<Game> sortedItems, Func<Game, int> compareToTarget)
    {
        ArgumentNullException.ThrowIfNull(sortedItems);
        ArgumentNullException.ThrowIfNull(compareToTarget);

        int low = 0;
        int high = sortedItems.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            Game candidate = sortedItems[mid];
            int cmp = compareToTarget(candidate);

            if (cmp == 0)
            {
                return candidate;
            }

            if (cmp < 0)
            {
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds all games whose title contains the given keyword (case-insensitive) via Linear Search.
    /// </summary>
    public List<Game> SearchByTitleContains(IEnumerable<Game> games, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return [];
        }

        string trimmed = keyword.Trim();
        return LinearSearch(games, g => g.Title.Contains(trimmed, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Finds all games matching the specified genre via Linear Search.
    /// </summary>
    public List<Game> SearchByGenre(IEnumerable<Game> games, GameGenre genre)
    {
        return LinearSearch(games, g => g.Genre == genre);
    }

    /// <summary>
    /// Sorts the games by Title using the configured <see cref="ISortStrategy{T}"/>
    /// and performs Binary Search for an exact case-insensitive title match.
    /// </summary>
    public Game? BinarySearchByExactTitle(IEnumerable<Game> games, string exactTitle)
    {
        ArgumentNullException.ThrowIfNull(games);
        if (string.IsNullOrWhiteSpace(exactTitle))
        {
            return null;
        }

        string target = exactTitle.Trim();
        List<Game> sorted = _sortStrategy.Sort(
            games,
            (a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase));

        return BinarySearch(
            sorted,
            candidate => string.Compare(candidate.Title, target, StringComparison.OrdinalIgnoreCase));
    }
}
