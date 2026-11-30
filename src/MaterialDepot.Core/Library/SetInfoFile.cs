using System.Text.Json;
using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Library;

/// <summary>
/// What the depot knows about the sets of a library folder beyond their files, kept in <c>materialdepot.json</c>
/// next to them so it moves and syncs with the set. Entries are keyed by the set's base name, since a folder can hold
/// more than one set.
/// </summary>
public static class SetInfoFile
{
    public const string FileName = "materialdepot.json";

    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>
    /// The tile sizes stored in <paramref name="directory"/>, by base name; empty when there is no file or it cannot be read.
    /// </summary>
    public static IReadOnlyDictionary<string, TileSize> ReadTileSizes(string directory)
    {
        var sizes = new Dictionary<string, TileSize>(StringComparer.OrdinalIgnoreCase);
        foreach (var (baseName, info) in Read(directory))
        {
            if (info.TileSize is { Width: > 0, Height: > 0 } size)
            {
                sizes[baseName] = size;
            }
        }

        return sizes;
    }

    /// <summary>
    /// Stores the tile size of the set <paramref name="baseName"/> in <paramref name="directory"/>, or removes it with
    /// <see langword="null"/>. The entries of other sets stay; the file goes when nothing is left in it.
    /// </summary>
    public static void WriteTileSize(string directory, string baseName, TileSize? size)
    {
        var sets = Read(directory);
        if (size is null)
        {
            sets.Remove(baseName);
        }
        else
        {
            sets[baseName] = (sets.GetValueOrDefault(baseName) ?? new SetInfo()) with { TileSize = size };
        }

        var path = Path.Combine(directory, FileName);
        sets = sets.Where(pair => pair.Value.TileSize is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase);
        if (sets.Count == 0)
        {
            File.Delete(path);
            return;
        }

        var ordered = new SortedDictionary<string, SetInfo>(sets, StringComparer.OrdinalIgnoreCase);
        File.WriteAllText(path, JsonSerializer.Serialize(new Contents(ordered), options));
    }

    private static Dictionary<string, SetInfo> Read(string directory)
    {
        var path = Path.Combine(directory, FileName);
        var sets = new Dictionary<string, SetInfo>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path))
        {
            return sets;
        }

        try
        {
            var stored = JsonSerializer.Deserialize<Contents>(File.ReadAllText(path), options)?.Sets;
            foreach (var (baseName, info) in stored ?? new Dictionary<string, SetInfo>())
            {
                // JSON may hold null where the types say otherwise.
                if (info is not null)
                {
                    sets[baseName] = info;
                }
            }
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            // A broken file is treated as empty; the next write replaces it.
        }

        return sets;
    }

    private sealed record Contents(IDictionary<string, SetInfo>? Sets);

    private sealed record SetInfo
    {
        public TileSize? TileSize { get; init; }
    }
}
