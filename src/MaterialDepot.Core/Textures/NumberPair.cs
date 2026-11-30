using System.Globalization;

namespace MaterialDepot.Core.Textures;

/// <summary>
/// Reads two positive numbers typed as <c>2 x 1.5</c>, or one that stands for both (<c>2</c>).
/// </summary>
internal static class NumberPair
{
    private static readonly char[] separators = ['x', 'X', '×', '*'];

    /// <summary>
    /// The pair, or <see langword="null"/> when <paramref name="text"/> is empty or holds anything else. A decimal
    /// comma counts as well as a point, whatever the language, since German users type a comma.
    /// </summary>
    public static (double First, double Second)? Parse(string? text)
    {
        var parts = (text ?? string.Empty).Split(separators, StringSplitOptions.TrimEntries);
        if (parts is not ([_] or [_, _]))
        {
            return null;
        }

        var numbers = parts.Select(ParseNumber).ToArray();
        if (numbers.Any(number => number is not > 0 || double.IsInfinity(number.Value)))
        {
            return null;
        }

        return (numbers[0]!.Value, numbers[^1]!.Value);
    }

    private static double? ParseNumber(string text) =>
        double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
}
