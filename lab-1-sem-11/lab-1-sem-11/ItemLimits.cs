namespace lab_1_sem_11;

public static class ItemLimits
{
    public const int DefaultMaxSize = 999;

    private static readonly Dictionary<string, int> Limits = new(StringComparer.OrdinalIgnoreCase)
    {
    };

    public static int Get(string item)
    {
        if (Limits.TryGetValue(item, out int max))
        {
            return max;
        }
        return DefaultMaxSize;
    }
}