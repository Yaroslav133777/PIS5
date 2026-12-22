namespace PIS5;

public class LevelStorage
{
    private readonly string _rootDirectory;

    public LevelStorage(string rootDirectory)
    {
        _rootDirectory = rootDirectory;
    }

    public string LevelsDirectory
    {
        get { return Path.Combine(_rootDirectory, "levels"); }
    }

    public static bool IsValidLevelName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        if (name == "." || name == "..")
            return false;

        foreach (char symbol in Path.GetInvalidFileNameChars())
        {
            if (name.Contains(symbol))
                return false;
        }

        return true;
    }

    public bool LevelExists(string name)
    {
        if (!IsValidLevelName(name))
            return false;

        return File.Exists(GetLevelPath(name));
    }

    public bool Save(Level level)
    {
        if (level == null || !IsValidLevelName(level.Name))
            return false;

        try
        {
            Directory.CreateDirectory(LevelsDirectory);

            var lines = new string[level.Height];
            for (int y = 0; y < level.Height; y++)
            {
                string line = "";
                for (int x = 0; x < level.Width; x++)
                {
                    line += ToChar(level.GetCell(x, y));
                }
                lines[y] = line;
            }

            File.WriteAllLines(GetLevelPath(level.Name), lines);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public Level? Load(string name)
    {
        if (!IsValidLevelName(name))
            return null;

        string path = GetLevelPath(name);
        if (!File.Exists(path))
            return null;

        try
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
                return null;

            int width = lines[0].Length;
            if (width == 0)
                return null;

            var level = new Level(name, lines.Length, width);

            for (int y = 0; y < lines.Length; y++)
            {
                if (lines[y].Length != width)
                    return null;

                for (int x = 0; x < width; x++)
                {
                    char symbol = lines[y][x];

                    CellType cell;
                    if (symbol == '.')
                        cell = CellType.Empty;
                    else if (symbol == 'P')
                        cell = CellType.Player;
                    else if (symbol == 'B')
                        cell = CellType.Box;
                    else if (symbol == '#')
                        cell = CellType.Wall;
                    else
                        return null;

                    if (!level.SetCell(x, y, cell))
                        return null;
                }
            }

            return level;
        }
        catch
        {
            return null;
        }
    }

    public bool Delete(string name)
    {
        if (!IsValidLevelName(name))
            return false;

        string path = GetLevelPath(name);
        if (!File.Exists(path))
            return false;

        try
        {
            File.Delete(path);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<string> GetLevelNames()
    {
        var names = new List<string>();

        try
        {
            if (!Directory.Exists(LevelsDirectory))
                return names;

            string[] files = Directory.GetFiles(LevelsDirectory, "*.txt");
            foreach (string file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (!string.IsNullOrEmpty(name))
                    names.Add(name);
            }

            names.Sort();
        }
        catch
        {
            return new List<string>();
        }

        return names;
    }

    public static char ToChar(CellType cellType)
    {
        if (cellType == CellType.Player)
            return 'P';
        if (cellType == CellType.Box)
            return 'B';
        if (cellType == CellType.Wall)
            return '#';

        return '.';
    }

    private string GetLevelPath(string name)
    {
        return Path.Combine(LevelsDirectory, name + ".txt");
    }
}
