using System.Text;

namespace lab_1_sem_10;

public static class PlayerFile
{
    public static (int Loaded, int Skipped) Load(string path, PlayerRegistry registry)
    {
        var loaded = 0;
        var skipped = 0;

        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var player = Parse(line);
            if (player != null && registry.AddPlayer(player)) loaded++;
            else skipped++;
        }

        return (loaded, skipped);
    }

    public static Player? Parse(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 4
            || !Player.IsValidLogin(parts[0])
            || !int.TryParse(parts[1], out var level) || level < 0
            || !int.TryParse(parts[2], out var health) || health < 0
            || !bool.TryParse(parts[3], out var isOnline))
        {
            return null;
        }

        return new Player(parts[0], level, health, isOnline);
    }

    public static void Generate(PlayerRegistry registry, int count)
    {
        var random = new Random(42);
        for (var i = 1; i <= count; i++)
        {
            registry.AddPlayer(new Player(
                $"Player{i:D5}",
                random.Next(1, 101),
                random.Next(0, 101),
                random.Next(2) == 0));
        }
    }
}