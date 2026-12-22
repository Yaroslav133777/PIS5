using PIS5;
using Xunit;

namespace PIS5.Tests;

public class LevelStorageTests
{
    private readonly string _rootDirectory;
    private readonly LevelStorage _storage;

    public LevelStorageTests()
    {
        _rootDirectory = Path.Combine(Path.GetTempPath(), "pis5-tests-" + Guid.NewGuid().ToString("N"));
        _storage = new LevelStorage(_rootDirectory);
    }

    [Fact]
    public void Save_CreatesFileNamedAfterLevel_InLevelsFolder()
    {
        var level = new Level("test", 2, 3);

        _storage.Save(level);

        var path = Path.Combine(_rootDirectory, "levels", "test.txt");
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void Save_WritesObjectsToFile()
    {
        var level = new Level("test", 2, 3);
        level.AddObject(0, 0, CellType.Player);
        level.AddObject(1, 0, CellType.Box);
        level.AddObject(0, 1, CellType.Wall);

        _storage.Save(level);

        var path = Path.Combine(_rootDirectory, "levels", "test.txt");
        Assert.Equal(new[]
        {
            "2 3",
            "0 0 игрок",
            "1 0 ящик",
            "0 1 стена"
        }, File.ReadAllLines(path));
    }

    [Fact]
    public void Load_ReadsSavedLevel()
    {
        var level = new Level("test", 2, 3);
        level.AddObject(0, 0, CellType.Player);
        level.AddObject(1, 0, CellType.Box);
        level.AddObject(0, 1, CellType.Wall);
        _storage.Save(level);

        var loaded = _storage.Load("test");

        Assert.NotNull(loaded);
        Assert.Equal("test", loaded.Name);
        Assert.Equal(2, loaded.Height);
        Assert.Equal(3, loaded.Width);
        Assert.Equal(CellType.Player, loaded.GetObject(0, 0)?.Type);
        Assert.Equal(CellType.Box, loaded.GetObject(1, 0)?.Type);
        Assert.Equal(CellType.Wall, loaded.GetObject(0, 1)?.Type);
    }

    [Fact]
    public void Load_ReadsOldMatrixFile()
    {
        Directory.CreateDirectory(_storage.LevelsDirectory);
        File.WriteAllLines(Path.Combine(_storage.LevelsDirectory, "old.txt"), new[]
        {
            "PB.",
            "#.."
        });

        var loaded = _storage.Load("old");

        Assert.NotNull(loaded);
        Assert.Equal(2, loaded.Height);
        Assert.Equal(3, loaded.Width);
        Assert.Equal(CellType.Player, loaded.GetObject(0, 0)?.Type);
        Assert.Equal(CellType.Box, loaded.GetObject(1, 0)?.Type);
        Assert.Equal(CellType.Wall, loaded.GetObject(0, 1)?.Type);
    }

    [Fact]
    public void Delete_RemovesLevelFile()
    {
        _storage.Save(new Level("test", 1, 1));
        var path = Path.Combine(_rootDirectory, "levels", "test.txt");

        _storage.Delete("test");

        Assert.False(File.Exists(path));
    }

    [Fact]
    public void GetLevelNames_ReturnsSavedLevels()
    {
        _storage.Save(new Level("first", 1, 1));
        _storage.Save(new Level("second", 1, 1));

        var names = _storage.GetLevelNames();

        Assert.Contains("first", names);
        Assert.Contains("second", names);
    }
}
