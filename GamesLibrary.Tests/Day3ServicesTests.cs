using GamesLibrary.Models;
using GamesLibrary.Services;

namespace GamesLibrary.Tests;

public class Day3ServicesTests
{
    private static GameLibraryService CreateService(out InMemoryGameRepository repo)
    {
        repo = new InMemoryGameRepository();
        var idGen = new IdGenerator();
        var factory = new GameFactory(idGen);
        return new GameLibraryService(repo, factory);
    }

    [Fact]
    public void IdGenerator_GeneratesSequentialIds_AndSyncsWithExisting()
    {
        var generator = new IdGenerator();

        Assert.Equal("GM-001", generator.NextId());
        Assert.Equal("GM-002", generator.NextId());

        generator.SyncWithExisting(["GM-005", "GM-012", "INVALID"]);
        Assert.Equal("GM-013", generator.NextId());
    }

    [Fact]
    public void Repository_CrudOperations_WorkAndPreventDuplicates()
    {
        var repo = new InMemoryGameRepository();
        var game = new DigitalGame("GM-001", "Hades", GameGenre.Indie, GamePlatform.PC, 2020, 9.5, 25m, "Steam", 15.0);

        repo.Add(game);
        Assert.Equal(1, repo.Count);
        Assert.True(repo.Exists("gm-001"));
        Assert.NotNull(repo.GetById("GM-001"));

        Assert.Throws<InvalidOperationException>(() => repo.Add(game));

        game.Title = "Hades (Updated)";
        Assert.True(repo.Update(game));
        Assert.Equal("Hades (Updated)", repo.GetById("GM-001")?.Title);

        Assert.True(repo.Delete("GM-001"));
        Assert.Equal(0, repo.Count);
        Assert.False(repo.Delete("GM-001"));
    }

    [Fact]
    public void GameFactory_CreatesDigitalAndPhysicalGames_WithUniqueIds()
    {
        var factory = new GameFactory(new IdGenerator());

        var digital = factory.CreateDigitalGame("Portal", GameGenre.Puzzle, GamePlatform.PC, 2007, 9.3, 10m, "Steam", 5.0);
        var physical = factory.CreatePhysicalGame("Mario Kart 8", GameGenre.Sports, GamePlatform.NintendoSwitch, 2017, 9.2, 60m, PhysicalCondition.Mint, true, "Shelf A");

        Assert.Equal("GM-001", digital.Id);
        Assert.Equal("GM-002", physical.Id);
        Assert.IsType<DigitalGame>(digital);
        Assert.IsType<PhysicalGame>(physical);
    }

    [Fact]
    public void GameLibraryService_FullWorkflow_AddUpdatePlaytimeCompleteDelete()
    {
        var service = CreateService(out _);

        var d1 = service.AddDigitalGame("Hollow Knight", GameGenre.Adventure, GamePlatform.PC, 2017, 9.6, 15m, "Steam", 9.0, hasDrm: false);
        var p1 = service.AddPhysicalGame("Elden Ring", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.8, 60m, PhysicalCondition.Mint, true, "Shelf 1");

        Assert.Equal(2, service.GetAllGames().Count);

        Assert.True(service.LogPlaytime(d1.Id, 12.5));
        Assert.Equal(12.5, service.GetGameById(d1.Id)?.PlayTimeHours);
        Assert.Equal(CompletionStatus.Playing, service.GetGameById(d1.Id)?.Status);

        Assert.True(service.MarkGameCompleted(d1.Id));
        Assert.Equal(CompletionStatus.Completed, service.GetGameById(d1.Id)?.Status);

        Assert.True(service.UpdateGameDetails(p1.Id, "Elden Ring: GOTY", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.9, 60m));
        Assert.Equal("Elden Ring: GOTY", service.GetGameById(p1.Id)?.Title);

        var stats = service.GetStatistics();
        Assert.Equal(2, stats.TotalGames);
        Assert.Equal(1, stats.DigitalCount);
        Assert.Equal(1, stats.PhysicalCount);
        Assert.Equal(1, stats.CompletedCount);
        Assert.Equal(12.5, stats.TotalPlayTimeHours);
        Assert.Equal(75.00m, stats.TotalPurchaseValue);

        Assert.True(service.DeleteGame(d1.Id));
        Assert.Single(service.GetAllGames());
    }

    [Fact]
    public void GameLibraryService_MissingId_ReturnsFalseGracefully()
    {
        var service = CreateService(out _);

        Assert.Null(service.GetGameById("GM-999"));
        Assert.False(service.UpdateGameDetails("GM-999", "Nope", GameGenre.Action, GamePlatform.PC, 2022, 5.0, 10m));
        Assert.False(service.LogPlaytime("GM-999", 2.0));
        Assert.False(service.MarkGameCompleted("GM-999"));
        Assert.False(service.DeleteGame("GM-999"));
    }
}
