namespace PIS5;

public class Level
{
    private readonly CellType?[,] _cells;

    public string Name { get; }
    public int Height { get; }
    public int Width { get; }

    public Level(string name, int height, int width)
    {
        Name = name;
        Height = height;
        Width = width;
        _cells = new CellType?[height, width];
    }

    public CellType? GetCell(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return null;

        return _cells[y, x];
    }

    public bool SetCell(int x, int y, CellType cellType)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return false;

        if (cellType == CellType.Player)
        {
            // Проверяем, нет ли уже игрока в другой клетке.
            for (int row = 0; row < Height; row++)
            {
                for (int col = 0; col < Width; col++)
                {
                    if (_cells[row, col] == CellType.Player && (col != x || row != y))
                        return false;
                }
            }
        }

        _cells[y, x] = cellType;
        return true;
    }

    public void RemoveCell(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;

        _cells[y, x] = null;
    }
}
