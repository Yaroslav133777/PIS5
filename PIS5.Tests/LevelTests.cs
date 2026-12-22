using PIS5;
using Xunit;

namespace PIS5.Tests;

public class LevelTests
{
    [Fact]
    public void AddObject_PlacesPlayerWallAndBox()
    {
        var level = new Level("test", 1, 3);

        level.AddObject(1, 1, CellType.Player);
        level.AddObject(2, 1, CellType.Wall);
        level.AddObject(3, 1, CellType.Box);

        Assert.Equal(CellType.Player, level.GetObject(1, 1)?.Type);
        Assert.Equal(CellType.Wall, level.GetObject(2, 1)?.Type);
        Assert.Equal(CellType.Box, level.GetObject(3, 1)?.Type);
    }

    [Fact]
    public void AddObject_LastCell_IsAllowed()
    {
        var level = new Level("test", 15, 10);

        Assert.True(level.AddObject(10, 15, CellType.Wall));
    }

    [Fact]
    public void ChangeAndRemoveObject()
    {
        var level = new Level("test", 2, 2);

        level.AddObject(2, 2, CellType.Wall);

        var obj = level.GetObject(2, 2);
        Assert.NotNull(obj);

        level.ChangeObject(obj, 1, 1, CellType.Box);

        Assert.Equal(CellType.Box, level.GetObject(1, 1)?.Type);
        Assert.Null(level.GetObject(2, 2));

        level.RemoveObject(1, 1);
        Assert.Null(level.GetObject(1, 1));
    }

    [Fact]
    public void AddObject_SecondPlayer_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);
        level.AddObject(1, 1, CellType.Player);

        var result = level.AddObject(2, 1, CellType.Player);

        Assert.False(result);
        Assert.Null(level.GetObject(2, 1));
    }

    [Fact]
    public void AddObject_OutsideField_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);

        Assert.False(level.AddObject(3, 1, CellType.Wall));
        Assert.False(level.AddObject(1, 3, CellType.Wall));
        Assert.False(level.AddObject(0, 1, CellType.Wall));
    }

    [Fact]
    public void AddObject_OccupiedCell_ReturnsFalse()
    {
        var level = new Level("test", 2, 2);
        level.AddObject(1, 1, CellType.Wall);

        Assert.False(level.AddObject(1, 1, CellType.Box));
        Assert.Equal(CellType.Wall, level.GetObject(1, 1)?.Type);
    }
}
