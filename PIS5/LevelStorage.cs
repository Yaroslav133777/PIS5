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

    public bool Save(Level level)
    {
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
        try
        {
            string[] lines = File.ReadAllLines(GetLevelPath(name));
            int width = lines[0].Length;
            var level = new Level(name, lines.Length, width);

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    char symbol = lines[y][x];
                    if (symbol == 'P')
                        level.SetCell(x, y, CellType.Player);
                    else if (symbol == 'B')
                        level.SetCell(x, y, CellType.Box);
                    else if (symbol == '#')
                        level.SetCell(x, y, CellType.Wall);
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
        try
        {
            File.Delete(GetLevelPath(name));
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
            string[] files = Directory.GetFiles(LevelsDirectory, "*.txt");
            foreach (string file in files)
            {
                names.Add(Path.GetFileNameWithoutExtension(file));
            }

            names.Sort();
        }
        catch
        {
            return new List<string>();
        }

        return names;
    }

    public static char ToChar(CellType? cellType)
    {
        if (cellType == null)
            return '.';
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
