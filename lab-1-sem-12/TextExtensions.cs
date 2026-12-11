using System.Text;

namespace GameReplay;

public static class TextExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y, string result)
    {
        builder.Append("Ход ").Append(step)
            .Append(" | (").Append(x).Append(", ").Append(y).Append(") | ")
            .AppendLine(result);
    }
}