namespace GamesLibrary.UI;

/// <summary>
/// Displays the application welcome banner in the console.
/// </summary>
public static class AppBanner
{
    /// <summary>
    /// Writes the formatted Games Library banner to the specified output writer (defaults to Console.Out).
    /// </summary>
    public static void Show(TextWriter? output = null)
    {
        var writer = output ?? Console.Out;
        writer.WriteLine("============================================================");
        writer.WriteLine("          GAMES LIBRARY MANAGEMENT SYSTEM (v1.0)            ");
        writer.WriteLine("============================================================");
        writer.WriteLine("  OOP | Design Patterns | Algorithms | JSON/TXT/CSV I/O     ");
        writer.WriteLine("------------------------------------------------------------");
    }
}
