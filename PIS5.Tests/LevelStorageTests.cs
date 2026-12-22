using PIS5;
using Xunit;

namespace PIS5.Tests;

public class LevelStorageTests : IDisposable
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
    public void Save_WritesMatrixToFile()
    {
        var level = new Level("test", 2, 3);
        level.SetCell(0, 0, CellType.Player);
        level.SetCell(1, 0, CellType.Box);
        level.SetCell(0, 1, CellType.Wall);

        _storage.Save(level);

        var path = Path.Combine(_rootDirectory, "levels", "test.txt");
        Assert.Equal(new[] { "PB.", "#.." }, File.ReadAllLines(path));
    }

    [Fact]
    public void Load_ReadsSavedLevel()
    {
        var level = new Level("test", 2, 3);
        level.SetCell(0, 0, CellType.Player);
        level.SetCell(1, 0, CellType.Box);
        level.SetCell(0, 1, CellType.Wall);
        _storage.Save(level);

        var loaded = _storage.Load("test");

        Assert.NotNull(loaded);
        Assert.Equal("test", loaded!.Name);
        Assert.Equal(2, loaded.Height);
        Assert.Equal(3, loaded.Width);
        Assert.Equal(CellType.Player, loaded.GetCell(0, 0));
        Assert.Equal(CellType.Box, loaded.GetCell(1, 0));
        Assert.Equal(CellType.Wall, loaded.GetCell(0, 1));
    }

    [Fact]
    public void Load_MissingLevel_ReturnsNull()
    {
        Assert.Null(_storage.Load("missing"));
    }

    [Fact]
    public void Save_InvalidName_ReturnsFalse()
    {
        var level = new Level("", 1, 1);

        Assert.False(_storage.Save(level));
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

    public void Dispose()
    {
        if (Directory.Exists(_rootDirectory))
        {
            Directory.Delete(_rootDirectory, true);
        }
    }
}
