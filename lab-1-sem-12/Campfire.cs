namespace GameReplay;

public sealed class Campfire : GameObject
{
    private const int HealAmount = 5;

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int healed = player.Heal(HealAmount);
        return $"Костёр восстановил {healed} здоровья. Здоровье: {player.Health}.";
    }
}