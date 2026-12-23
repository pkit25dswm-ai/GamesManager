using GamesLibrary.Models;

namespace GamesLibrary.Services;

/// <summary>
/// Factory Pattern implementation for creating validated <see cref="DigitalGame"/>
/// and <see cref="PhysicalGame"/> instances with generated IDs.
/// </summary>
public sealed class GameFactory
{
    private readonly IdGenerator _idGenerator;

    /// <summary>
    /// Initializes a new <see cref="GameFactory"/> using the given <see cref="IdGenerator"/>.
    /// </summary>
    public GameFactory(IdGenerator? idGenerator = null)
    {
        _idGenerator = idGenerator ?? new IdGenerator();
    }

    /// <summary>
    /// Creates a new <see cref="DigitalGame"/> with a generated unique ID.
    /// </summary>
    public DigitalGame CreateDigitalGame(
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        string storefront,
        double fileSizeGb,
        bool hasDrm = true,
        double playTimeHours = 0,
        CompletionStatus status = CompletionStatus.NotStarted)
    {
        string id = _idGenerator.NextId();
        return new DigitalGame(
            id,
            title,
            genre,
            platform,
            releaseYear,
            rating,
            price,
            storefront,
            fileSizeGb,
            hasDrm,
            playTimeHours,
            status);
    }

    /// <summary>
    /// Creates a new <see cref="PhysicalGame"/> with a generated unique ID.
    /// </summary>
    public PhysicalGame CreatePhysicalGame(
        string title,
        GameGenre genre,
        GamePlatform platform,
        int releaseYear,
        double rating,
        decimal price,
        PhysicalCondition condition,
        bool includesOriginalCase,
        string storageLocation,
        double playTimeHours = 0,
        CompletionStatus status = CompletionStatus.NotStarted)
    {
        string id = _idGenerator.NextId();
        return new PhysicalGame(
            id,
            title,
            genre,
            platform,
            releaseYear,
            rating,
            price,
            condition,
            includesOriginalCase,
            storageLocation,
            playTimeHours,
            status);
    }
}
