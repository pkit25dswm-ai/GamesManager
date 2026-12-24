using GamesLibrary.Models;
using GamesLibrary.Services;
using GamesLibrary.UI;

namespace GamesLibrary.Tests;

public class Day4UiAndValidationTests
{
    [Fact]
    public void InputValidator_ReadNonEmptyString_SkipsBlankLinesAndTrims()
    {
        using var input = new StringReader("\n   \n  Cyberpunk 2077  \n");
        using var output = new StringWriter();
        var validator = new InputValidator(input, output);

        string result = validator.ReadNonEmptyString("Title");

        Assert.Equal("Cyberpunk 2077", result);
        Assert.Contains("Input cannot be empty", output.ToString());
    }

    [Fact]
    public void InputValidator_ReadIntInRange_RejectsInvalidAndOutOfRangeValues()
    {
        using var input = new StringReader("abc\n15\n0\n5\n");
        using var output = new StringWriter();
        var validator = new InputValidator(input, output);

        int result = validator.ReadIntInRange("Choice", 1, 10);

        Assert.Equal(5, result);
        Assert.Contains("Please enter a whole number between 1 and 10", output.ToString());
    }

    [Fact]
    public void InputValidator_ReadYesNo_AcceptsValidResponsesAndRejectsInvalid()
    {
        using var input = new StringReader("maybe\nyes\nN\n");
        using var output = new StringWriter();
        var validator = new InputValidator(input, output);

        Assert.True(validator.ReadYesNo("Confirm"));
        Assert.False(validator.ReadYesNo("Confirm"));
        Assert.Contains("Please enter 'y' or 'n'", output.ToString());
    }

    [Fact]
    public void InputValidator_ReadEnum_SelectsExpectedEnumValue()
    {
        using var input = new StringReader("3\n");
        using var output = new StringWriter();
        var validator = new InputValidator(input, output);

        var genre = validator.ReadEnum<GameGenre>("Genre");

        Assert.Equal(GameGenre.RPG, genre);
    }

    [Fact]
    public void ConsoleMenu_ScriptedSession_AddsViewsLogsAndExitsCleanly()
    {
        string scriptedInput = string.Join("\n",
            "1",            // Add Digital Game
            "Balatro",      // Title
            "8",            // Genre: Indie
            "1",            // Platform: PC
            "2024",         // Release Year
            "9.5",          // Rating
            "15",           // Price
            "Steam",        // Storefront
            "0.5",          // Size GB
            "n",            // Has DRM: false
            "3",            // View All Games
            "6",            // Log Playtime
            "GM-001",       // ID
            "4.5",          // Hours
            "9",            // View Statistics
            "0"             // Exit
        ) + "\n";

        using var input = new StringReader(scriptedInput);
        using var output = new StringWriter();

        var repo = new InMemoryGameRepository();
        var service = new GameLibraryService(repo, new GameFactory(new IdGenerator()));
        var validator = new InputValidator(input, output);
        var menu = new ConsoleMenu(service, validator, output);

        menu.Run();

        string consoleText = output.ToString();
        Assert.Contains("GAMES LIBRARY MANAGEMENT SYSTEM", consoleText);
        Assert.Contains("Balatro", consoleText);
        Assert.Contains("Logged 4.5h for 'GM-001'", consoleText);
        Assert.Contains("Total Games          : 1", consoleText);
        Assert.Contains("Goodbye!", consoleText);
    }
}
