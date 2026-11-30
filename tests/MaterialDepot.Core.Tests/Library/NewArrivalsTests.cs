using MaterialDepot.Core.Downloads;
using MaterialDepot.Core.Library;
using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Tests.Library;

public sealed class NewArrivalsTests
{
    private static readonly string library = Path.Combine(Path.GetTempPath(), "Library");

    private readonly NewArrivals sut;

    public NewArrivalsTests()
    {
        sut = new NewArrivals();
    }

    [Fact]
    public void Contains_NothingArchived_IsFalse()
    {
        // Arrange
        var set = Set("Bricks", "TCom_Bricks_2K_albedo.tif");

        // Act & Assert
        sut.Contains(set).ShouldBeFalse();
    }

    [Fact]
    public void Contains_MapCopiedIntoTheSet_IsTrue()
    {
        // Arrange
        var set = Set("Bricks", "TCom_Bricks_2K_albedo.tif", "TCom_Bricks_2K_normal.tif");
        sut.Add(Result("Bricks", copied: ["TCom_Bricks_2K_normal.tif"]));

        // Act & Assert
        sut.Contains(set).ShouldBeTrue();
    }

    [Fact]
    public void Contains_PathDiffersInCaseAndForm_IsTrue()
    {
        // Arrange
        var set = Set("Bricks", "TCom_Bricks_2K_albedo.tif");
        var copied = Path.Combine(library, "Sub", "..", "BRICKS", "tcom_bricks_2k_albedo.tif");
        sut.Add(new ArchiveResult(Path.Combine(library, "BRICKS"), [copied], [], [], []));

        // Act & Assert
        sut.Contains(set).ShouldBeTrue();
    }

    [Fact]
    public void Contains_FilesOnlyAlreadyThere_IsFalse()
    {
        // Arrange
        var set = Set("Bricks", "TCom_Bricks_2K_albedo.tif");
        sut.Add(Result("Bricks", copied: [], alreadyThere: ["TCom_Bricks_2K_albedo.tif"]));

        // Act & Assert
        sut.Contains(set).ShouldBeFalse();
    }

    [Fact]
    public void Contains_OtherSetArchived_IsFalse()
    {
        // Arrange
        var set = Set("Bricks", "TCom_Bricks_2K_albedo.tif");
        sut.Add(Result("Gravel", copied: ["TCom_Gravel_2K_albedo.tif"]));

        // Act & Assert
        sut.Contains(set).ShouldBeFalse();
    }

    [Fact]
    public void Contains_OtherSetInTheSameFolder_IsFalse()
    {
        // Arrange
        var older = Set("Stone", "TCom_Stone_2K_albedo.tif");
        sut.Add(Result("Stone", copied: ["TCom_Granite_2K_albedo.tif"]));

        // Act & Assert
        sut.Contains(older).ShouldBeFalse();
    }

    private static TextureSet Set(string folder, params string[] fileNames)
    {
        var directory = Path.Combine(library, folder);
        var maps = fileNames.Select((fileName, index) => new MapFile(Path.Combine(directory, fileName), folder, (PbrMap)index))
            .ToDictionary(map => map.Map);
        return new TextureSet(folder, directory, maps);
    }

    private static ArchiveResult Result(string folder, string[] copied, string[]? alreadyThere = null)
    {
        var directory = Path.Combine(library, folder);
        return new ArchiveResult(
            directory,
            [.. copied.Select(fileName => Path.Combine(directory, fileName))],
            [.. (alreadyThere ?? []).Select(fileName => Path.Combine(directory, fileName))],
            [],
            []);
    }
}
