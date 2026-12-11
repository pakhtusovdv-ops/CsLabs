using GameReplay;

internal static class Program
{
    private static void Main()
    {
        World world = World.Load("world.txt");
        var targets = Scenario.Load("interactions.txt");
        ReplayScreen.Run(new GameSession(world, targets));
    }
}