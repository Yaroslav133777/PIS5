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
            Console.WriteLine("1. Добавить уровень");
            Console.WriteLine("2. Удалить уровень");
            Console.WriteLine("3. Изменить уровень");
            Console.WriteLine("4.Выход");

            var input = (Console.ReadLine() ?? "").Trim();

            Console.WriteLine();

            switch (input)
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
                case "4":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Нет такого пункта меню.");
                    break;
            }
        }
    }

    private void AddLevel()
    {
        Console.Write("Название уровня: ");
        var name = (Console.ReadLine() ?? "").Trim();

        var height = ReadInt("Высота поля: ");
        var width = ReadInt("Ширина поля: ");

        var level = new Level(name, height, width);

        Console.WriteLine("Добавляйте объекты в формате: x y имя (игрок, стена, ящик).");

        while (true)
        {
            Console.Write("Объект (x y имя): ");
            var input = (Console.ReadLine() ?? "").Trim();
            var parts = input.Split(' ');

            if (parts.Length != 3)
            {
                Console.WriteLine("Формат: x y имя");
                continue;
            }

            int x;
            int y;
            if (!int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y))
            {
                Console.WriteLine("Координаты должны быть числами.");
                continue;
            }

            var type = LevelStorage.FromName(parts[2]);
            if (type == null)
            {
                Console.WriteLine("Неизвестный объект. Используйте: игрок, стена, ящик.");
                continue;
            }

            if (!level.AddObject(x, y, type.Value))
            {
                Console.WriteLine("Не удалось поставить объект.");
                continue;
            }

            Console.Write("Добавить ещё объект? (да/нет): ");
            var answer = (Console.ReadLine() ?? "").Trim().ToLower();
            if (answer == "нет")
                break;
        }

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
        if (name == "")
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
        if (name == "")
            return;

        var level = _storage.Load(name);
        if (level == null)
        {
            Console.WriteLine("Не удалось загрузить уровень.");
            return;
        }

        PrintLevel(level);

        if (level.Objects.Count == 0)
        {
            Console.WriteLine("Объектов нет.");
            return;
        }

        var number = ReadInt("Номер объекта: ");

        Console.Write("Новая строка (x y имя), пустая строка — удалить: ");
        var input = (Console.ReadLine() ?? "").Trim();

        if (input == "")
        {
            level.Objects.RemoveAt(number - 1);
            _storage.Save(level);
            Console.WriteLine("Объект удалён.");
            return;
        }

        var parts = input.Split(' ');

        var type = LevelStorage.FromName(parts[2]);
        if (type == null)
        {
            Console.WriteLine("Неизвестный объект.");
            return;
        }

        var obj = level.Objects[number - 1];
        obj.X = int.Parse(parts[0]);
        obj.Y = int.Parse(parts[1]);
        obj.Type = type.Value;

        _storage.Save(level);

        Console.WriteLine("Уровень изменён.");
    }

    private string ChooseLevel(string title)
    {
        var names = _storage.GetLevelNames();
        if (names.Count == 0)
        {
            Console.WriteLine("Уровней пока нет.");
            return "";
        }

        Console.WriteLine(title);
        for (var i = 0; i < names.Count; i++)
            Console.WriteLine($"{i + 1}. {names[i]}");

        var number = ReadInt("Номер уровня (0 — отмена): ");
        if (number == 0)
            return "";

        return names[number - 1];
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = (Console.ReadLine() ?? "").Trim();

            int value;
            if (int.TryParse(input, out value))
                return value;

            Console.WriteLine("Введите число.");
        }
    }

    private void PrintLevel(Level level)
    {
        Console.WriteLine();
        Console.WriteLine($"Уровень \"{level.Name}\" ({level.Width}x{level.Height}):");

        for (var i = 0; i < level.Objects.Count; i++)
        {
            var obj = level.Objects[i];
            Console.WriteLine($"{i + 1}) {obj.X} {obj.Y} {LevelStorage.ToName(obj.Type)}");
        }
    }
}
