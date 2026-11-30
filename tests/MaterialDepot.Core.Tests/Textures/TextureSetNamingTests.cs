using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Tests.Textures;

public class TextureSetNamingTests
{
    [Theory]
    [InlineData("TCom_HeavyRust3_1K", "Heavy Rust 3")]
    [InlineData("TCom_Metal_GoldOld_1K", "Gold Old")]
    [InlineData("TCom_Rock_CliffVolcanic_2K", "Cliff Volcanic")]
    [InlineData("TCom_AncientFloorB_2K", "Ancient Floor B")]
    [InlineData("TCom_Wood_PlanksOld3_3.5x3.5_2K", "Planks Old 3")]
    [InlineData("TexturesCom_Ground_FarmlandDry_4.7x4.7_1K", "Farmland Dry")]
    [InlineData("aerial_rocks_04", "Aerial Rocks 04")]
    [InlineData("TCom_1K", "TCom_1K")]
    public void SuggestName_MakesAReadableName(string baseName, string expected)
    {
        // Act & Assert
        TextureSetNaming.SuggestName(baseName).ShouldBe(expected);
    }

    [Theory]
    [InlineData("TCom_Ground_GravelBlack_4x4_2K", 4.0, 4.0)]
    [InlineData("TCom_Rock_Base5_2x2_2K", 2.0, 2.0)]
    [InlineData("TCom_Wood_PlanksOld3_3.5x3.5_2K", 3.5, 3.5)]
    [InlineData("TexturesCom_Ground_FarmlandDry_4.7x4.7_1K", 4.7, 4.7)]
    [InlineData("TCom_Wood_Boards_2x1_2K", 2.0, 1.0)]
    public void TileSizeOf_ReadsTheSizeToken(string baseName, double width, double height)
    {
        // Act & Assert
        TextureSetNaming.TileSizeOf(baseName).ShouldBe(new TileSize(width, height));
    }

    [Fact]
    public void TileSizeOf_WithoutSizeToken_IsNull()
    {
        // Act & Assert
        TextureSetNaming.TileSizeOf("TCom_HeavyRust3_1K").ShouldBeNull();
    }
}
