using GamesLibrary.Interfaces;
using GamesLibrary.Models;

namespace GamesLibrary.Tests;

public class Day2DomainModelsTests
{
    [Fact]
    public void DigitalGame_ValidCreation_SetsPropertiesAndCalculatesValue()
    {
        var game = new DigitalGame(
            id: "GM-001",
            title: "  Hades II  ",
            genre: GameGenre.Indie,
            platform: GamePlatform.PC,
            releaseYear: 2024,
            rating: 9.4,
            price: 30.00m,
            storefront: "Steam",
            fileSizeGb: 12.5,
            hasDrm: false);

        Assert.Equal("GM-001", game.Id);
        Assert.Equal("Hades II", game.Title);
        Assert.Equal("Digital", game.FormatType);
        Assert.Equal(15.00m, game.CalculateEstimatedValue());
        Assert.IsAssignableFrom<IGameEntity>(game);
        Assert.Contains("DRM-Free", game.GetFormatDetails());
    }

    [Fact]
    public void PhysicalGame_ValidCreation_CalculatesConditionAndCaseBonus()
    {
        var mintWithCase = new PhysicalGame(
            id: "GM-002",
            title: "Elden Ring",
            genre: GameGenre.RPG,
            platform: GamePlatform.PlayStation,
            releaseYear: 2022,
            rating: 9.8,
            price: 60.00m,
            condition: PhysicalCondition.Mint,
            includesOriginalCase: true,
            storageLocation: "Shelf A");

        Assert.Equal("Physical", mintWithCase.FormatType);
        Assert.Equal(57.00m, mintWithCase.CalculateEstimatedValue()); // 60 * (0.85 + 0.10)
        Assert.Contains("Original Case", mintWithCase.GetFormatDetails());
    }

    [Fact]
    public void Polymorphism_GameList_DispatchesDerivedMethodsCorrectly()
    {
        List<Game> library =
        [
            new DigitalGame("GM-001", "Portal 2", GameGenre.Puzzle, GamePlatform.PC, 2011, 9.7, 20m, "Steam", 8.0, hasDrm: true),
            new PhysicalGame("GM-002", "Zelda: Breath of the Wild", GameGenre.Adventure, GamePlatform.NintendoSwitch, 2017, 9.9, 60m, PhysicalCondition.Sealed, true, "Cabinet 1")
        ];

        Assert.Equal("Digital", library[0].FormatType);
        Assert.Equal(8.00m, library[0].CalculateEstimatedValue());
        Assert.Equal("Physical", library[1].FormatType);
        Assert.Equal(66.00m, library[1].CalculateEstimatedValue());
        Assert.Contains("Steam", library[0].GetSummary());
        Assert.Contains("Cabinet 1", library[1].GetSummary());
    }

    [Fact]
    public void LogPlaytime_And_MarkCompleted_UpdateGameState()
    {
        var game = new DigitalGame("GM-003", "Celeste", GameGenre.Indie, GamePlatform.PC, 2018, 9.5, 20m, "itch.io", 1.2, hasDrm: false);

        Assert.Equal(CompletionStatus.NotStarted, game.Status);

        game.LogPlaytime(3.5);
        Assert.Equal(3.5, game.PlayTimeHours);
        Assert.Equal(CompletionStatus.Playing, game.Status);

        game.MarkCompleted();
        Assert.Equal(CompletionStatus.Completed, game.Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Game_EmptyTitle_ThrowsArgumentException(string invalidTitle)
    {
        Assert.Throws<ArgumentException>(() =>
            new DigitalGame("GM-004", invalidTitle, GameGenre.Action, GamePlatform.PC, 2020, 8.0, 10m, "Steam", 5.0));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(10.1)]
    public void Game_InvalidRating_ThrowsArgumentOutOfRangeException(double invalidRating)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DigitalGame("GM-005", "Test Game", GameGenre.Action, GamePlatform.PC, 2020, invalidRating, 10m, "Steam", 5.0));
    }

    [Fact]
    public void Game_InvalidReleaseYear_And_NegativePrice_ThrowExceptions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DigitalGame("GM-006", "Old Game", GameGenre.Action, GamePlatform.PC, 1965, 8.0, 10m, "Steam", 1.0));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PhysicalGame("GM-007", "Disk Game", GameGenre.Sports, GamePlatform.Xbox, 2021, 7.5, -5m, PhysicalCondition.Good, true, "Shelf B"));
    }

    [Fact]
    public void Game_LogPlaytimeZeroOrNegative_ThrowsArgumentOutOfRangeException()
    {
        var game = new DigitalGame("GM-008", "Hollow Knight", GameGenre.Adventure, GamePlatform.PC, 2017, 9.6, 15m, "Steam", 9.0);

        Assert.Throws<ArgumentOutOfRangeException>(() => game.LogPlaytime(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.LogPlaytime(-2.5));
    }
}
