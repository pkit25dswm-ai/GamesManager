using GamesLibrary.Interfaces;
using GamesLibrary.UI;

namespace GamesLibrary.Tests;

public class Day1AbstractionsTests
{
    [Fact]
    public void AppBanner_Show_WritesExpectedTitleToOutput()
    {
        using var writer = new StringWriter();

        AppBanner.Show(writer);
        var output = writer.ToString();

        Assert.Contains("GAMES LIBRARY MANAGEMENT SYSTEM", output);
        Assert.Contains("OOP | Design Patterns", output);
    }

    [Fact]
    public void CoreInterfaces_AreDefinedAndAccessible()
    {
        Assert.True(typeof(IGameEntity).IsInterface);
        Assert.True(typeof(IRepository<>).IsInterface);
        Assert.True(typeof(ISortStrategy<>).IsInterface);
        Assert.True(typeof(ISearchService<>).IsInterface);
        Assert.True(typeof(IPersistenceService<>).IsInterface);
        Assert.True(typeof(IActivityLogger).IsInterface);
    }

    [Fact]
    public void IRepository_HasExpectedCrudMembers()
    {
        var repoType = typeof(IRepository<IGameEntity>);

        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.Add)));
        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.GetById)));
        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.GetAll)));
        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.Update)));
        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.Delete)));
        Assert.NotNull(repoType.GetMethod(nameof(IRepository<IGameEntity>.Exists)));
    }
}
