using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Services;

/// <summary>
/// Seeds an initial catalog of sample digital and physical games when no saved data exists.
/// </summary>
public static class SampleDataSeeder
{
    /// <summary>
    /// Populates 6 sample games if the repository is currently empty and persists them if configured.
    /// </summary>
    public static int SeedIfEmpty(
        GameLibraryService libraryService,
        IPersistenceService<Game>? persistence = null,
        string? dataFilePath = null)
    {
        ArgumentNullException.ThrowIfNull(libraryService);

        if (libraryService.GetAllGames().Count > 0)
        {
            return 0;
        }

        libraryService.AddDigitalGame(
            "Hades II", GameGenre.Indie, GamePlatform.PC, 2024, 9.4, 29.99m,
            "Steam", 12.5, hasDrm: false, playTimeHours: 14.5, status: CompletionStatus.Playing);

        libraryService.AddDigitalGame(
            "Balatro", GameGenre.Indie, GamePlatform.PC, 2024, 9.6, 14.99m,
            "Steam", 0.2, hasDrm: false, playTimeHours: 22.0, status: CompletionStatus.Completed);

        libraryService.AddDigitalGame(
            "Cyberpunk 2077", GameGenre.RPG, GamePlatform.PC, 2020, 8.9, 59.99m,
            "GOG", 70.0, hasDrm: false, playTimeHours: 45.0, status: CompletionStatus.Playing);

        libraryService.AddPhysicalGame(
            "Elden Ring", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.8, 59.99m,
            PhysicalCondition.Mint, includesOriginalCase: true, storageLocation: "Shelf A",
            playTimeHours: 65.0, status: CompletionStatus.Completed);

        libraryService.AddPhysicalGame(
            "Zelda: Tears of the Kingdom", GameGenre.Adventure, GamePlatform.NintendoSwitch, 2023, 9.7, 69.99m,
            PhysicalCondition.Sealed, includesOriginalCase: true, storageLocation: "Cabinet 1",
            playTimeHours: 40.0, status: CompletionStatus.Playing);

        libraryService.AddPhysicalGame(
            "Forza Horizon 5", GameGenre.Sports, GamePlatform.Xbox, 2021, 9.1, 49.99m,
            PhysicalCondition.Good, includesOriginalCase: true, storageLocation: "Shelf B",
            playTimeHours: 18.0, status: CompletionStatus.OnHold);

        if (persistence is not null && !string.IsNullOrWhiteSpace(dataFilePath))
        {
            persistence.Save(libraryService.GetAllGames(), dataFilePath);
        }

        return libraryService.GetAllGames().Count;
    }
}
