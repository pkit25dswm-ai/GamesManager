using GamesLibrary.Algorithms;
using GamesLibrary.Models;

namespace GamesLibrary.Tests;

public class Day5AlgorithmsTests
{
    private static List<Game> CreateSampleGames() =>
    [
        new DigitalGame("GM-001", "Zelda Echoes", GameGenre.Adventure, GamePlatform.NintendoSwitch, 2024, 8.9, 59.99m, "eShop", 6.1),
        new DigitalGame("GM-002", "Balatro", GameGenre.Indie, GamePlatform.PC, 2024, 9.6, 14.99m, "Steam", 0.2),
        new PhysicalGame("GM-003", "Elden Ring", GameGenre.RPG, GamePlatform.PlayStation, 2022, 9.8, 59.99m, PhysicalCondition.Mint, true, "Shelf A"),
        new DigitalGame("GM-004", "Apex Legends", GameGenre.Action, GamePlatform.PC, 2019, 8.1, 0m, "EA App", 75.0),
        new PhysicalGame("GM-005", "Cyberpunk 2077", GameGenre.RPG, GamePlatform.Xbox, 2020, 8.7, 39.99m, PhysicalCondition.Good, true, "Shelf B")
    ];

    [Fact]
    public void ManualMergeSort_SortsByTitle_MatchesBuiltInSortAndDoesNotMutateInput()
    {
        var games = CreateSampleGames();
        var originalOrder = games.Select(g => g.Id).ToList();

        var manualSort = new ManualMergeSortStrategy<Game>();
        var builtInSort = new BuiltInSortStrategy<Game>();
        Comparison<Game> byTitle = (a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);

        var manualResult = manualSort.Sort(games, byTitle);
        var builtInResult = builtInSort.Sort(games, byTitle);

        Assert.Equal(builtInResult.Select(g => g.Title), manualResult.Select(g => g.Title));
        Assert.Equal(originalOrder, games.Select(g => g.Id)); // original list unchanged
    }

    [Fact]
    public void ManualMergeSort_SortsByRatingDescending_AndHandlesEmptyOrSingleItem()
    {
        var manualSort = new ManualMergeSortStrategy<Game>();
        Comparison<Game> byRatingDesc = (a, b) => b.Rating.CompareTo(a.Rating);

        Assert.Empty(manualSort.Sort([], byRatingDesc));

        var single = new List<Game> { CreateSampleGames()[0] };
        Assert.Single(manualSort.Sort(single, byRatingDesc));

        var sorted = manualSort.Sort(CreateSampleGames(), byRatingDesc);
        Assert.Equal("Elden Ring", sorted[0].Title);
        Assert.Equal("Apex Legends", sorted[^1].Title);
    }

    [Fact]
    public void LinearSearch_FindsMatchesByTitleKeywordAndGenre()
    {
        var games = CreateSampleGames();
        var searchService = new GameSearchService();

        var titleMatches = searchService.SearchByTitleContains(games, "ring");
        Assert.Single(titleMatches);
        Assert.Equal("Elden Ring", titleMatches[0].Title);

        var rpgMatches = searchService.SearchByGenre(games, GameGenre.RPG);
        Assert.Equal(2, rpgMatches.Count);
    }

    [Fact]
    public void BinarySearch_FindsExactTitle_AndReturnsNullWhenMissing()
    {
        var games = CreateSampleGames();
        var searchService = new GameSearchService(new ManualMergeSortStrategy<Game>());

        var found = searchService.BinarySearchByExactTitle(games, "balatro");
        var missing = searchService.BinarySearchByExactTitle(games, "NonExistentGame");

        Assert.NotNull(found);
        Assert.Equal("GM-002", found.Id);
        Assert.Null(missing);
    }

    [Fact]
    public void BinarySearch_EmptyCollection_ReturnsNull()
    {
        var searchService = new GameSearchService();

        var result = searchService.BinarySearchByExactTitle([], "Elden Ring");

        Assert.Null(result);
    }
}
