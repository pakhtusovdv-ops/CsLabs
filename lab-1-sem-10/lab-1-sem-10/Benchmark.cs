using System.Diagnostics;

namespace lab_1_sem_10;

public static class Benchmark
{
    public static void Run(PlayerRegistry registry, int iterations = 10000)
    {
        if (registry.Count == 0)
        {
            Console.WriteLine("Нет игроков");
            return;
        }

        var login = registry.GetAllPlayers()[registry.Count - 1].Login;

        registry.FindInList(login);
        registry.GetPlayerByLogin(login);

        var listTime = Measure(() => registry.FindInList(login), iterations);
        var dictionaryTime = Measure(() => registry.GetPlayerByLogin(login), iterations);

        Console.WriteLine($"Ищем {login}, повторов: {iterations}");
        Console.WriteLine($"Список: {listTime} мс");
        Console.WriteLine($"Словарь: {dictionaryTime} мс");
    }

    private static double Measure(Func<Player?> search, int iterations)
    {
        var stopwatch = Stopwatch.StartNew();
        for (var i = 0; i < iterations; i++)
        {
            search();
        }
        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }
}