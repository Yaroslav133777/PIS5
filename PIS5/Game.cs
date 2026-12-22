namespace PIS5;

public class Game
{
    private readonly LevelStorage _storage;

    public Game()
    {
        _storage = new LevelStorage(Directory.GetCurrentDirectory());
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить уровень");
            Console.WriteLine("2. Удалить уровень");
            Console.WriteLine("3. Изменить уровень");
            Console.Write("Выберите пункт: ");

            var input = Console.ReadLine();
            if (input == null)
                return;

            Console.WriteLine();

            switch (input.Trim())
            {
                case "1":
                    AddLevel();
                    break;
                case "2":
                    DeleteLevel();
                    break;
                case "3":
                    EditLevel();
                    break;
                default:
                    Console.WriteLine("Нет такого пункта меню.");
                    break;
            }
        }
    }

    private void AddLevel()
    {
        var name = ReadName();
        if (name == null)
            return;

        var height = ReadInt("Высота поля: ", 1, int.MaxValue);
        if (height == null)
            return;

        var width = ReadInt("Ширина поля: ", 1, int.MaxValue);
        if (width == null)
            return;

        var level = new Level(name, height.Value, width.Value);

        if (!_storage.Save(level))
        {
            Console.WriteLine("Не удалось сохранить уровень.");
            return;
        }

        Console.WriteLine($"Уровень \"{name}\" сохранён в levels/{name}.txt.");
    }

    private void DeleteLevel()
    {
        var name = ChooseLevel("Какой уровень удалить?");
        if (name == null)
            return;

        if (!_storage.Delete(name))
        {
            Console.WriteLine("Не удалось удалить уровень.");
            return;
        }

        Console.WriteLine($"Уровень \"{name}\" удалён.");
    }

    private void EditLevel()
    {
        var name = ChooseLevel("Какой уровень изменить?");
        if (name == null)
            return;

        var level = _storage.Load(name);
        if (level == null)
        {
            Console.WriteLine("Не удалось загрузить уровень.");
            return;
        }

        var changed = false;

        while (true)
        {
            PrintLevel(level);

            var x = ReadInt("x (-1 — закончить): ", -1, level.Width - 1);
            if (x == null || x == -1)
                break;

            var y = ReadInt($"y (0..{level.Height - 1}): ", 0, level.Height - 1);
            if (y == null)
                break;

            var current = level.GetCell(x.Value, y.Value);
            Console.WriteLine($"В клетке ({x}, {y}): {LevelStorage.ToChar(current)}");
            Console.WriteLine("1. Добавить объект");
            Console.WriteLine("2. Удалить объект");
            Console.WriteLine("3. Изменить объект");

            var action = ReadInt("Действие (0 — отмена): ", 0, 3);
            if (action == null)
                break;
            if (action.Value == 0)
                continue;

            if (action.Value == 1 && current != CellType.Empty)
            {
                Console.WriteLine("Клетка уже занята. Для замены объекта выберите «Изменить объект».");
                continue;
            }

            if ((action.Value == 2 || action.Value == 3) && current == CellType.Empty)
            {
                Console.WriteLine("В клетке нет объекта.");
                continue;
            }

            if (action.Value == 2)
            {
                level.SetCell(x.Value, y.Value, CellType.Empty);
                changed = true;
                continue;
            }

            var newType = AskObjectType();
            if (newType == null)
                continue;

            if (level.SetCell(x.Value, y.Value, newType.Value))
            {
                changed = true;
            }
            else
            {
                Console.WriteLine("Не удалось поставить объект: в уровне уже есть игрок.");
            }
        }

        if (!changed)
        {
            Console.WriteLine("Изменений нет.");
            return;
        }

        if (!_storage.Save(level))
        {
            Console.WriteLine("Не удалось сохранить изменения.");
            return;
        }

        Console.WriteLine($"Изменения сохранены в levels/{name}.txt.");
    }

    private string? ChooseLevel(string title)
    {
        var names = _storage.GetLevelNames();
        if (names.Count == 0)
        {
            Console.WriteLine("Уровней пока нет.");
            return null;
        }

        Console.WriteLine(title);
        for (var i = 0; i < names.Count; i++)
            Console.WriteLine($"{i + 1}. {names[i]}");

        var number = ReadInt("Номер уровня (0 — отмена): ", 0, names.Count);
        if (number == null || number == 0)
            return null;

        return names[number.Value - 1];
    }

    private string? ReadName()
    {
        while (true)
        {
            Console.Write("Название уровня: ");
            var input = Console.ReadLine();
            if (input == null)
                return null;

            var name = input.Trim();
            if (!LevelStorage.IsValidLevelName(name))
            {
                Console.WriteLine("Недопустимое название. Попробуйте ещё раз.");
                continue;
            }

            if (_storage.LevelExists(name))
            {
                Console.WriteLine("Уровень с таким названием уже существует.");
                continue;
            }

            return name;
        }
    }

    private CellType? AskObjectType()
    {
        Console.WriteLine("Тип объекта: 1 — игрок (P), 2 — ящик (B), 3 — стена (#).");
        var choice = ReadInt("Тип: ", 1, 3);
        if (choice == null)
            return null;

        if (choice.Value == 1)
            return CellType.Player;
        if (choice.Value == 2)
            return CellType.Box;

        return CellType.Wall;
    }

    private int? ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input == null)
                return null;

            if (int.TryParse(input.Trim(), out var value) && value >= min && value <= max)
                return value;

            if (max == int.MaxValue)
                Console.WriteLine($"Введите целое число не меньше {min}.");
            else
                Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    private void PrintLevel(Level level)
    {
        Console.WriteLine();
        Console.WriteLine($"Уровень \"{level.Name}\" ({level.Width}x{level.Height}):");

        Console.Write("   ");
        for (var x = 0; x < level.Width; x++)
            Console.Write(x % 10);
        Console.WriteLine();

        for (var y = 0; y < level.Height; y++)
        {
            Console.Write($"{y,2} ");
            for (var x = 0; x < level.Width; x++)
                Console.Write(LevelStorage.ToChar(level.GetCell(x, y)));
            Console.WriteLine();
        }

        Console.WriteLine("Обозначения: P — игрок, B — ящик, # — стена, . — пусто.");
    }
}
