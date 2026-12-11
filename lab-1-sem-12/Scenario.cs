using System.Collections.Generic;
using System.IO;

namespace GameReplay;

public static class Scenario
{
    public static IReadOnlyList<ReplayCell> Load(string path)
    {
        var targets = new List<ReplayCell>();

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split('|');
            targets.Add(new ReplayCell(int.Parse(parts[0]), int.Parse(parts[1])));
        }

        return targets;
    }
}