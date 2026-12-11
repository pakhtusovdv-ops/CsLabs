using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GameReplay;

public sealed class World
{
    private static readonly Dictionary<char, Func<int, int, GameObject>> Factories = new()
    {
        ['M'] = (x, y) => new Monster(x, y),
        ['F'] = (x, y) => new Campfire(x, y),
        ['C'] = (x, y) => new Chest(x, y)
    };

    private readonly bool[,] _walls;
    private readonly GameObject?[,] _objects;

    private World(int width, int height)
    {
        Width = width;
        Height = height;
        _walls = new bool[height, width];
        _objects = new GameObject?[height, width];
    }

    public int Width { get; }

    public int Height { get; }

    public Player Player { get; } = new Player();

    public ReplayCell PlayerPosition { get; private set; }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        var world = new World(int.Parse(size[0]), int.Parse(size[1]));

        for (int y = 0; y < world.Height; y++)
        {
            string row = lines[y + 1];
            for (int x = 0; x < world.Width; x++)
            {
                char symbol = row[x];

                if (symbol == '#')
                {
                    world._walls[y, x] = true;
                }
                else if (symbol == 'P')
                {
                    world.PlayerPosition = new ReplayCell(x, y);
                }
                else if (Factories.TryGetValue(symbol, out Func<int, int, GameObject>? create))
                {
                    world._objects[y, x] = create(x, y);
                }
            }
        }

        return world;
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return null;
        }

        return _objects[y, x];
    }

    public IReadOnlyList<string> GetMapRows()
    {
        var rows = new List<string>(Height);
        var row = new StringBuilder(Width);

        for (int y = 0; y < Height; y++)
        {
            row.Clear();
            for (int x = 0; x < Width; x++)
            {
                row.Append(GetSymbol(x, y));
            }

            rows.Add(row.ToString());
        }

        return rows;
    }

    private char GetSymbol(int x, int y)
    {
        if (_walls[y, x])
        {
            return '#';
        }

        GameObject? obj = _objects[y, x];
        if (obj != null)
        {
            return obj.MapSymbol;
        }

        return PlayerPosition == new ReplayCell(x, y) ? 'P' : '.';
    }
}