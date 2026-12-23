using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Services;

/// <summary>
/// In-memory implementation of the Repository Pattern for <see cref="Game"/> entities.
/// Uses a <see cref="Dictionary{TKey, TValue}"/> for O(1) ID lookups and a <see cref="List{T}"/>
/// to preserve insertion order.
/// </summary>
public sealed class InMemoryGameRepository : IRepository<Game>
{
    private readonly Dictionary<string, Game> _byId = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Game> _items = [];

    /// <inheritdoc />
    public int Count => _items.Count;

    /// <inheritdoc />
    public void Add(Game entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (_byId.ContainsKey(entity.Id))
        {
            throw new InvalidOperationException($"A game with ID '{entity.Id}' already exists.");
        }

        _byId.Add(entity.Id, entity);
        _items.Add(entity);
    }

    /// <inheritdoc />
    public Game? GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        return _byId.TryGetValue(id.Trim(), out var game) ? game : null;
    }

    /// <inheritdoc />
    public IReadOnlyList<Game> GetAll() => _items.AsReadOnly();

    /// <inheritdoc />
    public bool Update(Game entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (!_byId.ContainsKey(entity.Id))
        {
            return false;
        }

        _byId[entity.Id] = entity;
        int index = _items.FindIndex(g => string.Equals(g.Id, entity.Id, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            _items[index] = entity;
        }

        return true;
    }

    /// <inheritdoc />
    public bool Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        string normalizedId = id.Trim();
        if (!_byId.Remove(normalizedId))
        {
            return false;
        }

        int index = _items.FindIndex(g => string.Equals(g.Id, normalizedId, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            _items.RemoveAt(index);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Exists(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        return _byId.ContainsKey(id.Trim());
    }

    /// <summary>
    /// Replaces all stored games with the provided sequence (used during persistence load).
    /// </summary>
    public void ReplaceAll(IEnumerable<Game> games)
    {
        ArgumentNullException.ThrowIfNull(games);

        _byId.Clear();
        _items.Clear();

        foreach (var game in games)
        {
            Add(game);
        }
    }
}
