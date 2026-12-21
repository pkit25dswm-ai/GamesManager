namespace GamesLibrary.Interfaces;

/// <summary>
/// Generic Repository Pattern contract for CRUD operations on domain entities.
/// </summary>
/// <typeparam name="T">Entity type implementing <see cref="IGameEntity"/>.</typeparam>
public interface IRepository<T> where T : IGameEntity
{
    /// <summary>
    /// Gets the total number of stored entities.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    void Add(T entity);

    /// <summary>
    /// Retrieves an entity by its unique identifier, or null if not found.
    /// </summary>
    T? GetById(string id);

    /// <summary>
    /// Returns a read-only list of all stored entities.
    /// </summary>
    IReadOnlyList<T> GetAll();

    /// <summary>
    /// Updates an existing entity in the repository. Returns true if updated; false if not found.
    /// </summary>
    bool Update(T entity);

    /// <summary>
    /// Deletes an entity by its unique identifier. Returns true if deleted; false if not found.
    /// </summary>
    bool Delete(string id);

    /// <summary>
    /// Checks whether an entity with the given identifier exists.
    /// </summary>
    bool Exists(string id);
}
