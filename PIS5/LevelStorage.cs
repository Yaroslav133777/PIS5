namespace PIS5;

public class LevelStorage
{
    private readonly string _rootDirectory;

    public LevelStorage(string rootDirectory)
    {
        if (string.IsNullOrWhiteSpace(rootDirectory))
            throw new ArgumentException("Путь к корневой папке не может быть пустым.", nameof(rootDirectory));

        _rootDirectory = rootDirectory;
    }

    public string LevelsDirectory => Path.Combine(_rootDirectory, "levels");

    public static bool IsValidLevelName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;
        if (name == "." || name == "..")
            return false;
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return false;
        if (name.Contains(Path.DirectorySeparatorChar) || name.Contains(Path.AltDirectorySeparatorChar))
            return false;

        return true;
    }

    public bool LevelExists(string name)
    {
        EnsureValidLevelName(name);
        return File.Exists(GetLevelPath(name));
    }

    public void Save(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        EnsureValidLevelName(level.Name);
        Directory.CreateDirectory(LevelsDirectory);

        var lines = new string[level.Height];
        for (var y = 0; y < level.Height; y++)
        {
            var chars = new char[level.Width];
            for (var x = 0; x < level.Width; x++)
                chars[x] = ToChar(level.GetCell(x, y));
            lines[y] = new string(chars);
        }

        File.WriteAllLines(GetLevelPath(level.Name), lines);
    }

    public Level Load(string name)
    {
        EnsureValidLevelName(name);
        var lines = File.ReadAllLines(GetLevelPath(name));
        if (lines.Length == 0)
            throw new InvalidDataException($"Файл уровня \"{name}\" пуст.");

        var width = lines[0].Length;
        if (width == 0)
            throw new InvalidDataException($"Первая строка уровня \"{name}\" пуста.");

        var level = new Level(name, lines.Length, width);
        for (var y = 0; y < lines.Length; y++)
        {
            if (lines[y].Length != width)
                throw new InvalidDataException($"Строка {y + 1} уровня \"{name}\" имеет другую длину.");

            for (var x = 0; x < width; x++)
            {
                try
                {
                    level.SetCell(x, y, FromChar(lines[y][x]));
                }
                catch (InvalidOperationException ex)
                {
                    throw new InvalidDataException($"В уровне \"{name}\" несколько игроков.", ex);
                }
            }
        }

        return level;
    }

    public void Delete(string name)
    {
        EnsureValidLevelName(name);
        var path = GetLevelPath(name);
        if (File.Exists(path))
            File.Delete(path);
    }

    public IReadOnlyList<string> GetLevelNames()
    {
        if (!Directory.Exists(LevelsDirectory))
            return Array.Empty<string>();

        return Directory.GetFiles(LevelsDirectory, "*.txt")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    internal static char ToChar(CellType cellType) => cellType switch
    {
        CellType.Empty => '.',
        CellType.Player => 'P',
        CellType.Wall => '#',
        CellType.Box => 'B',
        _ => throw new ArgumentOutOfRangeException(nameof(cellType), cellType, "Неизвестный тип объекта.")
    };

    internal static CellType FromChar(char symbol) => symbol switch
    {
        '.' => CellType.Empty,
        'P' => CellType.Player,
        '#' => CellType.Wall,
        'B' => CellType.Box,
        _ => throw new InvalidDataException($"Неизвестный символ объекта: \"{symbol}\".")
    };

    private string GetLevelPath(string name) => Path.Combine(LevelsDirectory, name + ".txt");

    private static void EnsureValidLevelName(string name)
    {
        if (!IsValidLevelName(name))
            throw new ArgumentException("Недопустимое название уровня.", nameof(name));
    }
}
