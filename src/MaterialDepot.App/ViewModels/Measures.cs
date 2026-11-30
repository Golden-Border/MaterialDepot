using System.Globalization;
using MaterialDepot.Core.Stride;
using MaterialDepot.Core.Textures;

namespace MaterialDepot.App.ViewModels;

/// <summary>
/// Numbers as the text fields show them, in the UI culture; <see cref="TileSize.Parse"/> and
/// <see cref="UvScale.Parse"/> read them back.
/// </summary>
internal static class Measures
{
    public static string Format(double value) => value.ToString("0.####", CultureInfo.CurrentCulture);

    /// <summary>
    /// <c>2 x 2</c>, or empty without a size.
    /// </summary>
    public static string Format(TileSize? size) => size is null ? string.Empty : $"{Format(size.Width)} x {Format(size.Height)}";

    /// <summary>
    /// One number when X and Y look the same, else <c>X x Y</c>.
    /// </summary>
    public static string Format(UvScale scale) =>
        Format(scale.X) == Format(scale.Y) ? Format(scale.X) : $"{Format(scale.X)} x {Format(scale.Y)}";
}
