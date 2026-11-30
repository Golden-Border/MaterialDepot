using MaterialDepot.Core.Textures;

namespace MaterialDepot.Core.Tests.Textures;

public class TileSizeTests
{
    [Theory]
    [InlineData("2x2", 2.0, 2.0)]
    [InlineData(" 2 x 1,5 ", 2.0, 1.5)]
    [InlineData("0.2 × 0.2", 0.2, 0.2)]
    [InlineData("3 X 4", 3.0, 4.0)]
    [InlineData("0,2", 0.2, 0.2)]
    public void Parse_ReadsWidthAndHeightOrOneNumberForBoth(string text, double width, double height)
    {
        // Act & Assert
        TileSize.Parse(text).ShouldBe(new TileSize(width, height));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("2 x")]
    [InlineData("2 x 2 x 2")]
    [InlineData("0 x 2")]
    [InlineData("-1")]
    [InlineData("two")]
    public void Parse_AnythingElse_IsNull(string? text)
    {
        // Act & Assert
        TileSize.Parse(text).ShouldBeNull();
    }
}
