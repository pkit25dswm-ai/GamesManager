using System.Globalization;

namespace GamesLibrary.UI;

/// <summary>
/// Reusable console input validation helper supporting injectable streams for testability.
/// </summary>
public sealed class InputValidator
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    /// <summary>
    /// Initializes a new <see cref="InputValidator"/> using the specified reader/writer
    /// (defaults to <see cref="Console.In"/> and <see cref="Console.Out"/>).
    /// </summary>
    public InputValidator(TextReader? input = null, TextWriter? output = null)
    {
        _input = input ?? Console.In;
        _output = output ?? Console.Out;
    }

    /// <summary>
    /// Prompts until the user enters a non-empty string.
    /// </summary>
    public string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            _output.Write($"{prompt}: ");
            string? line = _input.ReadLine();
            if (line is null)
            {
                throw new InvalidOperationException("Unexpected end of input stream.");
            }

            if (!string.IsNullOrWhiteSpace(line))
            {
                return line.Trim();
            }

            _output.WriteLine("  [!] Input cannot be empty. Please try again.");
        }
    }

    /// <summary>
    /// Prompts until the user enters an integer within [min, max].
    /// </summary>
    public int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            _output.Write($"{prompt} ({min}-{max}): ");
            string? line = _input.ReadLine();
            if (line is null)
            {
                throw new InvalidOperationException("Unexpected end of input stream.");
            }

            if (int.TryParse(line.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) &&
                value >= min && value <= max)
            {
                return value;
            }

            _output.WriteLine($"  [!] Please enter a whole number between {min} and {max}.");
        }
    }

    /// <summary>
    /// Prompts until the user enters a floating-point number within [min, max].
    /// </summary>
    public double ReadDoubleInRange(string prompt, double min, double max)
    {
        while (true)
        {
            _output.Write($"{prompt} ({min:F1}-{max:F1}): ");
            string? line = _input.ReadLine();
            if (line is null)
            {
                throw new InvalidOperationException("Unexpected end of input stream.");
            }

            if (double.TryParse(line.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) &&
                value >= min && value <= max)
            {
                return Math.Round(value, 2);
            }

            _output.WriteLine($"  [!] Please enter a number between {min:F1} and {max:F1}.");
        }
    }

    /// <summary>
    /// Prompts until the user enters a decimal number greater than or equal to <paramref name="min"/>.
    /// </summary>
    public decimal ReadDecimalMin(string prompt, decimal min)
    {
        while (true)
        {
            _output.Write($"{prompt} (>= {min:F2}): ");
            string? line = _input.ReadLine();
            if (line is null)
            {
                throw new InvalidOperationException("Unexpected end of input stream.");
            }

            if (decimal.TryParse(line.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) &&
                value >= min)
            {
                return Math.Round(value, 2);
            }

            _output.WriteLine($"  [!] Please enter a valid amount >= {min:F2}.");
        }
    }

    /// <summary>
    /// Prompts for a yes/no response (y/yes/n/no).
    /// </summary>
    public bool ReadYesNo(string prompt)
    {
        while (true)
        {
            _output.Write($"{prompt} (y/n): ");
            string? line = _input.ReadLine();
            if (line is null)
            {
                throw new InvalidOperationException("Unexpected end of input stream.");
            }

            string normalized = line.Trim().ToLowerInvariant();
            if (normalized is "y" or "yes")
            {
                return true;
            }

            if (normalized is "n" or "no")
            {
                return false;
            }

            _output.WriteLine("  [!] Please enter 'y' or 'n'.");
        }
    }

    /// <summary>
    /// Displays numbered choices for <typeparamref name="TEnum"/> and returns the selected value.
    /// </summary>
    public TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
    {
        TEnum[] values = Enum.GetValues<TEnum>();
        _output.WriteLine($"{prompt}:");
        for (int i = 0; i < values.Length; i++)
        {
            _output.WriteLine($"  {i + 1}. {values[i]}");
        }

        int choice = ReadIntInRange("Select option", 1, values.Length);
        return values[choice - 1];
    }
}
