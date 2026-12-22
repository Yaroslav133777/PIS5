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
    public void NewLevel_HasNoObjects()
    {
        var level = new Level("test", 2, 3);

        Assert.Empty(level.Objects);
    }

    [Fact]
    public void AddObject_PlacesPlayerWallAndBox()
    {
        var level = new Level("test", 1, 3);

        level.AddObject(0, 0, CellType.Player);
        level.AddObject(1, 0, CellType.Wall);
        level.AddObject(2, 0, CellType.Box);

        Assert.Equal(CellType.Player, level.GetObject(0, 0)!.Type);
        Assert.Equal(CellType.Wall, level.GetObject(1, 0)!.Type);
        Assert.Equal(CellType.Box, level.GetObject(2, 0)!.Type);
    }

    [Fact]
    public void ChangeAndRemoveObject()
    {
        var level = new Level("test", 2, 2);

        level.AddObject(1, 1, CellType.Wall);
        level.ChangeObject(1, 1, CellType.Box);
        Assert.Equal(CellType.Box, level.GetObject(1, 1)!.Type);

        level.RemoveObject(1, 1);
        Assert.Null(level.GetObject(1, 1));
    }

    [Fact]
    public void AddObject_SecondPlayer_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);
        level.AddObject(0, 0, CellType.Player);

        var result = level.AddObject(1, 0, CellType.Player);

        Assert.False(result);
        Assert.Null(level.GetObject(1, 0));
    }

    [Fact]
    public void AddObject_OutsideField_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);

        Assert.False(level.AddObject(2, 0, CellType.Wall));
        Assert.False(level.AddObject(0, 2, CellType.Wall));
    }

    [Fact]
    public void AddObject_OccupiedCell_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);
        level.AddObject(0, 0, CellType.Wall);

        Assert.False(level.AddObject(0, 0, CellType.Box));
        Assert.Equal(CellType.Wall, level.GetObject(0, 0)!.Type);
    }
}
