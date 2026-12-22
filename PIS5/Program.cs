namespace PIS5;

public class Program
{
    public static void Main(string[] args)
    {
        var storage = new LevelStorage(Directory.GetCurrentDirectory());

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить уровень");
            Console.WriteLine("2. Удалить уровень");
            Console.WriteLine("3. Изменить уровень");
            Console.Write("Выберите пункт: ");

            var input = Console.ReadLine();
            if (input is null)
                return;

            Console.WriteLine();

            switch (input.Trim())
            {
                case "1":
                    AddLevel(storage);
                    break;
                case "2":
                    DeleteLevel(storage);
                    break;
                case "3":
                    EditLevel(storage);
                    break;
                default:
                    Console.WriteLine("Нет такого пункта меню.");
                    break;
            }
        }
    }

    private static void AddLevel(LevelStorage storage)
    {
        var name = ReadName(storage);
        if (name is null)
            return;

        var height = ReadInt("Высота поля: ", 1, int.MaxValue);
        if (height is null)
            return;

        var width = ReadInt("Ширина поля: ", 1, int.MaxValue);
        if (width is null)
            return;

        var level = new Level(name, height.Value, width.Value);

        try
        {
            storage.Save(level);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось сохранить уровень: {ex.Message}");
            return;
        }

        Console.WriteLine($"Уровень \"{name}\" сохранён в levels/{name}.txt.");
    }

    private static void DeleteLevel(LevelStorage storage)
    {
        var name = ChooseLevel(storage, "Какой уровень удалить?");
        if (name is null)
            return;

        try
        {
            storage.Delete(name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось удалить уровень: {ex.Message}");
            return;
        }

        Console.WriteLine($"Уровень \"{name}\" удалён.");
    }

    private static void EditLevel(LevelStorage storage)
    {
        var name = ChooseLevel(storage, "Какой уровень изменить?");
        if (name is null)
            return;

        Level level;
        try
        {
            level = storage.Load(name);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось загрузить уровень: {ex.Message}");
            return;
        }

        var changed = false;

        while (true)
        {
            PrintLevel(level);

            var x = ReadInt("x (-1 — закончить): ", -1, level.Width - 1);
            if (x is null || x == -1)
                break;

            var y = ReadInt($"y (0..{level.Height - 1}): ", 0, level.Height - 1);
            if (y is null)
                break;

            var current = level.GetCell(x.Value, y.Value);
            Console.WriteLine($"В клетке ({x}, {y}): {LevelStorage.ToChar(current)}");
            Console.WriteLine("1. Добавить объект");
            Console.WriteLine("2. Удалить объект");
            Console.WriteLine("3. Изменить объект");

            var action = ReadInt("Действие (0 — отмена): ", 0, 3);
            if (action is null)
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
            if (newType is null)
                continue;

            try
            {
                level.SetCell(x.Value, y.Value, newType.Value);
                changed = true;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        if (!changed)
        {
            Console.WriteLine("Изменений нет.");
            return;
        }

        try
        {
            storage.Save(level);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось сохранить уровень: {ex.Message}");
            return;
        }

        Console.WriteLine($"Изменения сохранены в levels/{name}.txt.");
    }

    private static string? ChooseLevel(LevelStorage storage, string title)
    {
        var names = storage.GetLevelNames();
        if (names.Count == 0)
        {
            Console.WriteLine("Уровней пока нет.");
            return null;
        }

        Console.WriteLine(title);
        for (var i = 0; i < names.Count; i++)
            Console.WriteLine($"{i + 1}. {names[i]}");

        var number = ReadInt("Номер уровня (0 — отмена): ", 0, names.Count);
        if (number is null || number == 0)
            return null;

        return names[number.Value - 1];
    }

    private static string? ReadName(LevelStorage storage)
    {
        while (true)
        {
            Console.Write("Название уровня: ");
            var input = Console.ReadLine();
            if (input is null)
                return null;

            var name = input.Trim();
            if (!LevelStorage.IsValidLevelName(name))
            {
                Console.WriteLine("Недопустимое название. Попробуйте ещё раз.");
                continue;
            }

            if (storage.LevelExists(name))
            {
                Console.WriteLine("Уровень с таким названием уже существует.");
                continue;
            }

            return name;
        }
    }

    private static CellType? AskObjectType()
    {
        Console.WriteLine("Тип объекта: 1 — игрок (P), 2 — ящик (B), 3 — стена (#).");
        var choice = ReadInt("Тип: ", 1, 3);
        if (choice is null)
            return null;

        return choice.Value switch
        {
            1 => CellType.Player,
            2 => CellType.Box,
            _ => CellType.Wall
        };
    }

    private static int? ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input is null)
                return null;

            if (int.TryParse(input.Trim(), out var value) && value >= min && value <= max)
                return value;

            if (max == int.MaxValue)
                Console.WriteLine($"Введите целое число не меньше {min}.");
            else
                Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    private static void PrintLevel(Level level)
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
