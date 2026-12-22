namespace PIS5;

public class LevelStorage
{
    private readonly string _rootDirectory;

    public LevelStorage(string rootDirectory)
    {
        _rootDirectory = rootDirectory;
    }

    public string LevelsDirectory => Path.Combine(_rootDirectory, "levels");

    public bool Save(Level level)
    {
        try
        {
            Directory.CreateDirectory(LevelsDirectory);

            var lines = new List<string>();
            lines.Add(level.Height + " " + level.Width);

            foreach (var obj in level.Objects)
                lines.Add(obj.X + " " + obj.Y + " " + ToName(obj.Type));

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
            var lines = File.ReadAllLines(GetLevelPath(name));
            var size = lines[0].Split(' ');

            if (size.Length == 2)
            {
                var level = new Level(name, int.Parse(size[0]), int.Parse(size[1]));

                for (var i = 1; i < lines.Length; i++)
                {
                    var parts = lines[i].Split(' ');
                    var type = FromName(parts[2]);
                    if (type == null)
                        return null;

                    if (!level.AddObject(int.Parse(parts[0]), int.Parse(parts[1]), type.Value))
                        return null;
                }

                return level;
            }

            // Старый формат: матрица из символов P, B, # и .
            var oldLevel = new Level(name, lines.Length, lines[0].Length);

            for (var y = 0; y < lines.Length; y++)
            {
                for (var x = 0; x < lines[y].Length; x++)
                {
                    var symbol = lines[y][x];

                    if (symbol == 'P')
                        oldLevel.AddObject(x + 1, y + 1, CellType.Player);
                    else if (symbol == 'B')
                        oldLevel.AddObject(x + 1, y + 1, CellType.Box);
                    else if (symbol == '#')
                        oldLevel.AddObject(x + 1, y + 1, CellType.Wall);
                }
            }

            return oldLevel;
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
        try
        {
            return Directory.GetFiles(LevelsDirectory, "*.txt")
                .Select(file => Path.GetFileNameWithoutExtension(file))
                .OrderBy(name => name)
                .ToList();
        }
        catch
        {
            return new List<string>();
        }
    }

    public static string ToName(CellType cellType)
    {
        if (cellType == CellType.Player)
            return "игрок";
        if (cellType == CellType.Wall)
            return "стена";

        return "ящик";
    }

    public static CellType? FromName(string name)
    {
        name = name.ToLower();

        if (name == "игрок")
            return CellType.Player;
        if (name == "стена")
            return CellType.Wall;
        if (name == "ящик")
            return CellType.Box;

        return null;
    }

    private string GetLevelPath(string name)
    {
        return Path.Combine(LevelsDirectory, name + ".txt");
    }
}
