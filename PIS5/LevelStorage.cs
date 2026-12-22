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

            var lines = new List<string>();
            lines.Add(level.Height + " " + level.Width);

            foreach (var obj in level.Objects)
            {
                lines.Add(obj.X + " " + obj.Y + " " + ToName(obj.Type));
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
            string[] size = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int height = int.Parse(size[0]);
            int width = int.Parse(size[1]);

            var level = new Level(name, height, width);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int x = int.Parse(parts[0]);
                int y = int.Parse(parts[1]);

                var type = FromName(parts[2]);
                if (type == null)
                    return null;

                if (!level.AddObject(x, y, type.Value))
                    return null;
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

        if (name == "игрок" || name == "p" || name == "player")
            return CellType.Player;
        if (name == "стена" || name == "#" || name == "wall")
            return CellType.Wall;
        if (name == "ящик" || name == "b" || name == "box")
            return CellType.Box;

        return null;
    }

    private string GetLevelPath(string name)
    {
        return Path.Combine(LevelsDirectory, name + ".txt");
    }
}
