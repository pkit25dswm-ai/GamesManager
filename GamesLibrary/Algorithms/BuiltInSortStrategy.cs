using GamesLibrary.Interfaces;

namespace GamesLibrary.Algorithms;

/// <summary>
/// Strategy Pattern implementation wrapping .NET's built-in <see cref="List{T}.Sort(Comparison{T})"/>
/// (IntroSort) for benchmarking and correctness comparison against <see cref="ManualMergeSortStrategy{T}"/>.
/// </summary>
/// <typeparam name="T">Type of elements to sort.</typeparam>
public sealed class BuiltInSortStrategy<T> : ISortStrategy<T>
{
    /// <inheritdoc />
    public string Name => "Built-in .NET Sort";

    /// <inheritdoc />
    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        List<T> copy = [.. items];
        copy.Sort(comparison);
        return copy;
    }
}
