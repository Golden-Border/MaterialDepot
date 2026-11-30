namespace MaterialDepot.Core.Textures;

/// <summary>
/// The maps of one PBR material, as they lie in a folder.
/// </summary>
/// <param name="Name">The display name; in the library the folder name.</param>
/// <param name="Directory">The folder the files are in.</param>
/// <param name="Maps">One file per map.</param>
public sealed record TextureSet(string Name, string Directory, IReadOnlyDictionary<PbrMap, MapFile> Maps)
{
    public MapFile? Albedo => Maps.GetValueOrDefault(PbrMap.Albedo);

    /// <summary>
    /// What identifies the set within its folder: the base name of the albedo, else of the first map.
    /// </summary>
    public string BaseName => (Albedo ?? Maps.OrderBy(pair => pair.Key).Select(pair => pair.Value).FirstOrDefault())?.BaseName ?? string.Empty;

    /// <summary>
    /// The real-world size of one tile: as stored in the library (see <see cref="Library.SetInfoFile"/>), else as the
    /// file names state it; <see langword="null"/> when neither knows it.
    /// </summary>
    public TileSize? TileSize { get; init; }
}
