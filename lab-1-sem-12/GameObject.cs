namespace GameReplay;

public abstract class GameObject
{
    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int X { get; }

    public int Y { get; }

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);
}