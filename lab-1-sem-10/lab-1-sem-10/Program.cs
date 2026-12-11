using System.Text;

namespace lab_1_sem_10;

class Program
{
    private static readonly PlayerRegistry Registry = new();
    private static readonly RoomManager Rooms = new();

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        LoadPlayers(args.Length > 0 ? args[0] : "players.csv");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Все игроки");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить игрока");
            Console.WriteLine("6 - Информация об игроке");
            Console.WriteLine("7 - Скорость поиска");
            Console.WriteLine("8 - Создать комнату");
            Console.WriteLine("9 - Переместить в комнату");
            Console.WriteLine("10 - Комнаты");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": ConnectPlayer(); break;
                case "2": DisconnectPlayer(); break;
                case "3": ShowAll(); break;
                case "4": FindPlayer(); break;
                case "5": EditPlayer(); break;
                case "6": ShowInfo(); break;
                case "7": Benchmark.Run(Registry); break;
                case "8": CreateRoom(); break;
                case "9": MovePlayer(); break;
                case "10": ShowRooms(); break;
                case "0":
                case null: return;
                default: Console.WriteLine("Нет такой команды"); break;
            }
        }
    }

    private static void LoadPlayers(string path)
    {
        if (!File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, path);

        if (File.Exists(path))
        {
            var (loaded, skipped) = PlayerFile.Load(path, Registry);
            Console.WriteLine($"Загружено: {loaded}, пропущено: {skipped}");
        }
        else
        {
            PlayerFile.Generate(Registry, 10000);
            Console.WriteLine("players.csv не найден, создано 10000 игроков");
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static int? ReadNumber(string prompt)
    {
        if (int.TryParse(ReadText(prompt), out var value) && value >= 0)
            return value;

        Console.WriteLine("Неверное число");
        return null;
    }

    private static Player? AskPlayer()
    {
        var player = Registry.GetPlayerByLogin(ReadText("Логин: "));
        if (player == null) Console.WriteLine("Игрок не найден");
        return player;
    }

    private static void ConnectPlayer()
    {
        var login = ReadText("Логин: ");
        var player = Registry.GetPlayerByLogin(login);

        if (player != null)
        {
            Console.WriteLine(player.Connect() ? "Подключен" : "Уже в сети");
            return;
        }

        if (!Player.IsValidLogin(login))
        {
            Console.WriteLine("Неверный логин");
            return;
        }

        if (ReadNumber("Уровень: ") is not int level) return;
        if (ReadNumber("Здоровье: ") is not int health) return;

        Registry.AddPlayer(new Player(login, level, health, true));
        Console.WriteLine("Игрок добавлен");
    }

    private static void DisconnectPlayer()
    {
        if (AskPlayer() is not Player player) return;

        if (player.Disconnect())
        {
            Rooms.RemoveFromRoom(player);
            Console.WriteLine("Отключен");
        }
        else
        {
            Console.WriteLine("Уже не в сети");
        }
    }

    private static void ShowAll()
    {
        foreach (var player in Registry.GetAllPlayers())
            Console.WriteLine(player);

        Console.WriteLine($"Всего: {Registry.Count}");
    }

    private static void FindPlayer()
    {
        if (AskPlayer() is Player player)
            Console.WriteLine($"Найден: {player.Login}");
    }

    private static void ShowInfo()
    {
        if (AskPlayer() is not Player player) return;

        Console.WriteLine(player);
        Console.WriteLine($"Комната: {Rooms.GetRoomOf(player)?.Name ?? "нет"}");
    }

    private static void EditPlayer()
    {
        if (AskPlayer() is not Player player) return;

        switch (ReadText("Что менять (1 - логин, 2 - уровень, 3 - здоровье): "))
        {
            case "1":
                var renamed = Registry.RenamePlayer(player.Login, ReadText("Новый логин: "));
                Console.WriteLine(renamed ? "Готово" : "Такой логин нельзя");
                break;
            case "2":
                if (ReadNumber("Новый уровень: ") is int level && player.ChangeLevel(level))
                    Console.WriteLine("Готово");
                break;
            case "3":
                if (ReadNumber("Новое здоровье: ") is int health && player.ChangeHealth(health))
                    Console.WriteLine("Готово");
                break;
            default:
                Console.WriteLine("Нет такого пункта");
                break;
        }
    }

    private static void CreateRoom()
    {
        var created = Rooms.CreateRoom(ReadText("Название комнаты: "));
        Console.WriteLine(created ? "Комната создана" : "Не получилось создать");
    }

    private static void MovePlayer()
    {
        if (AskPlayer() is not Player player) return;

        var moved = Rooms.MovePlayer(player, ReadText("Комната: "));
        Console.WriteLine(moved
            ? "Перемещен"
            : "Не получилось переместить");
    }

    private static void ShowRooms()
    {
        if (!Rooms.Rooms.Any()) Console.WriteLine("Комнат нет");

        foreach (var room in Rooms.Rooms)
        {
            Console.WriteLine($"{room.Name} ({room.Players.Count}):");
            foreach (var player in room.Players)
                Console.WriteLine($"  {player.Login}");
        }
    }
}