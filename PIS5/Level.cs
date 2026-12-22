namespace PIS5;

public class Level
{
    private readonly CellType[,] _cells;
    private int _playerX = -1;
    private int _playerY = -1;

    public string Name { get; }
    public int Height { get; }
    public int Width { get; }

    public Level(string name, int height, int width)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название уровня не может быть пустым.", nameof(name));
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Высота поля должна быть больше нуля.");
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Ширина поля должна быть больше нуля.");

        Name = name;
        Height = height;
        Width = width;
        _cells = new CellType[height, width];
    }

    public CellType GetCell(int x, int y)
    {
        CheckCoordinates(x, y);
        return _cells[y, x];
    }

    public void SetCell(int x, int y, CellType cellType)
    {
        CheckCoordinates(x, y);

        if (cellType == CellType.Player)
        {
            if (_playerX >= 0 && (_playerX != x || _playerY != y))
                throw new InvalidOperationException("В уровне уже есть игрок.");

            _playerX = x;
            _playerY = y;
        }
        else if (_playerX == x && _playerY == y)
        {
            _playerX = -1;
            _playerY = -1;
        }

        _cells[y, x] = cellType;
    }

    private void CheckCoordinates(int x, int y)
    {
        if (x < 0 || x >= Width)
            throw new ArgumentOutOfRangeException(nameof(x), "Координата x находится вне поля.");
        if (y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y), "Координата y находится вне поля.");
    }
}
