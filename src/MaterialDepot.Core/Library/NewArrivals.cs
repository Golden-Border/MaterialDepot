using MaterialDepot.Core.Downloads;
using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Library;

/// <summary>
/// The map files put into the library from the downloads while the program runs, so the sets they belong to can be
/// shown as new. Nothing is stored: after a restart no set is new.
/// </summary>
public sealed class NewArrivals
{
    private readonly HashSet<string> files = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Remembers the files an archive wrote. Files that were already in the library do not make a set new.
    /// </summary>
    public void Add(ArchiveResult result) => files.UnionWith(result.Copied.Select(Path.GetFullPath));

    /// <summary>
    /// Whether one of the set's maps arrived in this session.
    /// </summary>
    public bool Contains(TextureSet set) => files.Count > 0 && set.Maps.Values.Any(map => files.Contains(Path.GetFullPath(map.Path)));
}
