namespace GameReplay;

public sealed class Monster : GameObject
{
    private const int Damage = 10;

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        int dealt = player.TakeDamage(Damage);
        return $"Монстр нанёс {dealt} урона. Здоровье: {player.Health}.";
    }
}