using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Stride;

/// <summary>
/// How often a material repeats its textures per UV unit, the <c>UVScale</c> override of a <c>.sdmat</c>.
/// </summary>
public readonly record struct UvScale(double X, double Y)
{
    public static UvScale One { get; } = new(1, 1);

    /// <summary>
    /// Reads <c>2.5</c> for both directions or <c>2 x 1</c> for X and Y; <see langword="null"/> for anything else.
    /// </summary>
    public static UvScale? Parse(string? text) => NumberPair.Parse(text) is var (x, y) ? new UvScale(x, y) : null;
}
