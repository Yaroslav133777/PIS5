namespace PIS5;

public class Level
{
    public string Name { get; }
    public int Height { get; }
    public int Width { get; }
    public List<LevelObject> Objects { get; } = new List<LevelObject>();

    public Level(string name, int height, int width)
    {
        Name = name;
        Height = height;
        Width = width;
    }

    public LevelObject? GetObject(int x, int y)
    {
        foreach (var obj in Objects)
        {
            if (obj.X == x && obj.Y == y)
                return obj;
        }

        return null;
    }

    public bool AddObject(int x, int y, CellType cellType)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return false;

        if (GetObject(x, y) != null)
            return false;

        if (cellType == CellType.Player && HasPlayer())
            return false;

        Objects.Add(new LevelObject { X = x, Y = y, Type = cellType });
        return true;
    }

    public bool ChangeObject(int x, int y, CellType cellType)
    {
        var obj = GetObject(x, y);
        if (obj == null)
            return false;

        if (cellType == CellType.Player && obj.Type != CellType.Player && HasPlayer())
            return false;

        obj.Type = cellType;
        return true;
    }

    public bool RemoveObject(int x, int y)
    {
        var obj = GetObject(x, y);
        if (obj == null)
            return false;

        Objects.Remove(obj);
        return true;
    }

    private bool HasPlayer()
    {
        foreach (var obj in Objects)
        {
            if (obj.Type == CellType.Player)
                return true;
        }

        return false;
    }
}
