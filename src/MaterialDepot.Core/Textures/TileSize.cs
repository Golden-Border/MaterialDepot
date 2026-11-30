namespace MaterialDepot.Core.Textures;

/// <summary>
/// The area one tile of a texture covers in the real world, as textures.com states it for most sets (2 x 2 m, 20 x 20 cm).
/// </summary>
/// <param name="Width">Metres along the texture's width, the U direction.</param>
/// <param name="Height">Metres along the texture's height, the V direction.</param>
public sealed record TileSize(double Width, double Height)
{
    /// <summary>
    /// Reads <c>2 x 2</c>, <c>0,2 × 0,2</c> or a single number for a square tile; <see langword="null"/> for
    /// anything else, an empty text included.
    /// </summary>
    public static TileSize? Parse(string? text) => NumberPair.Parse(text) is var (width, height) ? new TileSize(width, height) : null;
}
