using GamesLibrary.Interfaces;

namespace GamesLibrary.Algorithms;

/// <summary>
/// Strategy Pattern implementation of a genuine manual top-down Merge Sort algorithm.
/// Time complexity: O(n log n) guaranteed; Space complexity: O(n); Stable sort.
/// </summary>
/// <typeparam name="T">Type of elements to sort.</typeparam>
public sealed class ManualMergeSortStrategy<T> : ISortStrategy<T>
{
    /// <inheritdoc />
    public string Name => "Manual Merge Sort";

    /// <inheritdoc />
    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        List<T> list = [.. items];
        if (list.Count <= 1)
        {
            return list;
        }

        return MergeSortRecursive(list, 0, list.Count - 1, comparison);
    }

    private static List<T> MergeSortRecursive(List<T> source, int left, int right, Comparison<T> comparison)
    {
        if (left == right)
        {
            return [source[left]];
        }

        int mid = left + (right - left) / 2;
        List<T> leftSorted = MergeSortRecursive(source, left, mid, comparison);
        List<T> rightSorted = MergeSortRecursive(source, mid + 1, right, comparison);

        return Merge(leftSorted, rightSorted, comparison);
    }

    private static List<T> Merge(List<T> left, List<T> right, Comparison<T> comparison)
    {
        var merged = new List<T>(left.Count + right.Count);
        int i = 0;
        int j = 0;

        while (i < left.Count && j < right.Count)
        {
            // <= 0 preserves stability when elements compare equal
            if (comparison(left[i], right[j]) <= 0)
            {
                merged.Add(left[i]);
                i++;
            }
            else
            {
                merged.Add(right[j]);
                j++;
            }
        }

        while (i < left.Count)
        {
            merged.Add(left[i]);
            i++;
        }

        while (j < right.Count)
        {
            merged.Add(right[j]);
            j++;
        }

        return merged;
    }
}
