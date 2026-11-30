using MaterialDepot.Core.Library;
using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Tests.Library;

public sealed class SetInfoFileTests : IDisposable
{
    private readonly TempDirectory temp = new();

    public void Dispose() => temp.Dispose();

    [Fact]
    public void ReadTileSizes_AfterWrite_GivesTheSizePerBaseName()
    {
        // Arrange
        SetInfoFile.WriteTileSize(temp.Path, "TCom_Rock_Cliff_A_2K", new TileSize(2, 2));
        SetInfoFile.WriteTileSize(temp.Path, "TCom_Rock_Cliff_B_2K", new TileSize(3, 1.5));

        // Act
        var sizes = SetInfoFile.ReadTileSizes(temp.Path);

        // Assert
        sizes["TCom_Rock_Cliff_A_2K"].ShouldBe(new TileSize(2, 2));
        sizes["tcom_rock_cliff_b_2k"].ShouldBe(new TileSize(3, 1.5));
    }

    [Fact]
    public void WriteTileSize_WithNull_RemovesTheEntryAndAnEmptyFile()
    {
        // Arrange
        SetInfoFile.WriteTileSize(temp.Path, "A", new TileSize(2, 2));
        SetInfoFile.WriteTileSize(temp.Path, "B", new TileSize(1, 1));

        // Act
        SetInfoFile.WriteTileSize(temp.Path, "A", null);
        var afterFirst = SetInfoFile.ReadTileSizes(temp.Path);
        SetInfoFile.WriteTileSize(temp.Path, "B", null);

        // Assert
        afterFirst.Keys.ShouldBe(["B"]);
        File.Exists(temp.Combine(SetInfoFile.FileName)).ShouldBeFalse();
    }

    [Fact]
    public void ReadTileSizes_WithoutFile_IsEmpty()
    {
        // Act & Assert
        SetInfoFile.ReadTileSizes(temp.Path).ShouldBeEmpty();
    }

    [Fact]
    public void ReadTileSizes_BrokenFile_IsEmpty()
    {
        // Arrange
        File.WriteAllText(temp.Combine(SetInfoFile.FileName), "{ not json");

        // Act & Assert
        SetInfoFile.ReadTileSizes(temp.Path).ShouldBeEmpty();
    }

    [Fact]
    public void WriteTileSize_WritesReadableJson()
    {
        // Act
        SetInfoFile.WriteTileSize(temp.Path, "TCom_Rock_Base5_2x2_2K", new TileSize(2, 2));

        // Assert
        var json = File.ReadAllText(temp.Combine(SetInfoFile.FileName));
        json.ShouldContain("\"TCom_Rock_Base5_2x2_2K\"");
        json.ShouldContain("\"tileSize\"");
        json.ShouldContain("\"width\": 2");
    }
}
