using PIS5;
using Xunit;

namespace PIS5.Tests;

public class LevelTests
{
    [Fact]
    public void NewLevel_HasNameHeightAndWidth()
    {
        var level = new Level("test", 3, 4);

        Assert.Equal("test", level.Name);
        Assert.Equal(3, level.Height);
        Assert.Equal(4, level.Width);
    }

    [Fact]
    public void NewLevel_AllCellsAreEmpty()
    {
        var level = new Level("test", 2, 3);

        for (var y = 0; y < level.Height; y++)
        {
            for (var x = 0; x < level.Width; x++)
            {
                Assert.Equal(CellType.Empty, level.GetCell(x, y));
            }
        }
    }

    [Fact]
    public void SetCell_PlacesPlayerWallAndBox()
    {
        var level = new Level("test", 1, 3);

        level.SetCell(0, 0, CellType.Player);
        level.SetCell(1, 0, CellType.Wall);
        level.SetCell(2, 0, CellType.Box);

        Assert.Equal(CellType.Player, level.GetCell(0, 0));
        Assert.Equal(CellType.Wall, level.GetCell(1, 0));
        Assert.Equal(CellType.Box, level.GetCell(2, 0));
    }

    [Fact]
    public void SetCell_ChangesAndRemovesObject()
    {
        var level = new Level("test", 2, 2);

        level.SetCell(1, 1, CellType.Wall);
        level.SetCell(1, 1, CellType.Box);
        Assert.Equal(CellType.Box, level.GetCell(1, 1));

        level.SetCell(1, 1, CellType.Empty);
        Assert.Equal(CellType.Empty, level.GetCell(1, 1));
    }

    [Fact]
    public void SetCell_SecondPlayer_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);
        level.SetCell(0, 0, CellType.Player);

        var result = level.SetCell(1, 0, CellType.Player);

        Assert.False(result);
        Assert.Equal(CellType.Empty, level.GetCell(1, 0));
    }

    [Fact]
    public void SetCell_OutsideField_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);

        Assert.False(level.SetCell(2, 0, CellType.Wall));
        Assert.False(level.SetCell(0, 2, CellType.Wall));
    }
}
