using System;

namespace GameReplay;

public sealed class Player
{
    public const int MaxHealth = 30;

    public int Health { get; private set; } = MaxHealth;

    public int TakeDamage(int amount)
    {
        int before = Health;
        Health = Math.Max(0, Health - amount);
        return before - Health;
    }

    public int Heal(int amount)
    {
        int before = Health;
        Health = Math.Min(MaxHealth, Health + amount);
        return Health - before;
    }
}