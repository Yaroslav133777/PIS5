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

        var changed = false;

        while (true)
        {
            PrintLevel(level);

            var x = ReadInt("x (-1 — закончить): ");
            if (x == -1)
                break;

            var y = ReadInt("y: ");

            var current = level.GetObject(x, y);
            if (current == null)
                Console.WriteLine($"В клетке ({x}, {y}): пусто");
            else
                Console.WriteLine($"В клетке ({x}, {y}): {LevelStorage.ToName(current.Type)}");

            Console.WriteLine("1. Добавить объект");
            Console.WriteLine("2. Удалить объект");
            Console.WriteLine("3. Изменить объект");

            var action = ReadInt("Действие (0 — отмена): ");
            if (action == 0)
                continue;

            if (action == 1 && current != null)
            {
                Console.WriteLine("Клетка уже занята.");
                continue;
            }

            if ((action == 2 || action == 3) && current == null)
            {
                Console.WriteLine("В клетке нет объекта.");
                continue;
            }

            if (action == 2)
            {
                level.RemoveObject(x, y);
                changed = true;
                continue;
            }

            var newType = AskObjectType();

            if (action == 1)
            {
                if (level.AddObject(x, y, newType))
                    changed = true;
                else
                    Console.WriteLine("Не удалось поставить объект.");
            }
            else
            {
                if (level.ChangeObject(x, y, newType))
                    changed = true;
                else
                    Console.WriteLine("Не удалось изменить объект.");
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

    private CellType AskObjectType()
    {
        while (true)
        {
            Console.WriteLine("Тип объекта: 1 — игрок, 2 — ящик, 3 — стена.");
            var choice = ReadInt("Тип: ");

            if (choice == 1)
                return CellType.Player;
            if (choice == 2)
                return CellType.Box;
            if (choice == 3)
                return CellType.Wall;

            Console.WriteLine("Нет такого типа.");
        }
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

        if (level.Objects.Count == 0)
        {
            Console.WriteLine("Объектов нет.");
            return;
        }

        foreach (var obj in level.Objects)
            Console.WriteLine($"{obj.X} {obj.Y} {LevelStorage.ToName(obj.Type)}");
    }
}
