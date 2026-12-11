namespace lab_1_sem_11;

public class ItemStack : IEquatable<ItemStack>, IComparable<ItemStack>
{
    public string Item { get; }
    public int Count { get; }

    public int MaxSize => ItemLimits.Get(Item);

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название предмета не может быть пустым");
        }
        if (count <= 0)
        {
            throw new ArgumentException("Количество предметов должно быть больше нуля");
        }
        Item = item.Trim();
        Count = count;
    }

    public static ItemStack Parse(string line)
    {
        string[] parts = line.Split('|');
        if (parts.Length != 2 || !int.TryParse(parts[1].Trim(), out int count))
        {
            throw new FormatException($"Неверный формат строки: \"{line}\"");
        }
        return new ItemStack(parts[0], count);
    }

    public bool IsSameItem(ItemStack other)
    {
        return string.Equals(Item, other.Item, StringComparison.OrdinalIgnoreCase);
    }

    private void EnsureSameItem(ItemStack other)
    {
        if (!IsSameItem(other))
        {
            throw new InvalidOperationException($"Нельзя выполнить операцию над разными предметами: {Item} и {other.Item}");
        }
    }

    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        left.EnsureSameItem(right);
        return new ItemStack(left.Item, left.Count + right.Count);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        ArgumentNullException.ThrowIfNull(stack);
        if (amount <= 0)
        {
            throw new ArgumentException("Нужно убрать положительное количество предметов");
        }
        if (amount >= stack.Count)
        {
            throw new InvalidOperationException($"Нельзя убрать {amount} из стопки, в которой {stack.Count}: стопка не может остаться пустой");
        }
        return new ItemStack(stack.Item, stack.Count - amount);
    }

    public static ItemStack operator -(ItemStack left, ItemStack right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        left.EnsureSameItem(right);
        return left - right.Count;
    }

    public static bool operator ==(ItemStack? left, ItemStack? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }
        if (left is null || right is null)
        {
            return false;
        }
        return left.Equals(right);
    }

    public static bool operator !=(ItemStack? left, ItemStack? right)
    {
        return !(left == right);
    }

    public static bool operator <(ItemStack left, ItemStack right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(ItemStack left, ItemStack right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(ItemStack left, ItemStack right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(ItemStack left, ItemStack right)
    {
        return left.CompareTo(right) >= 0;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0)
        {
            throw new ArgumentException("Количество частей должно быть положительным");
        }
        if (parts > Count)
        {
            throw new InvalidOperationException($"Нельзя разделить {Count} предметов на {parts} частей");
        }

        int baseSize = Count / parts;
        int remainder = Count % parts;

        List<ItemStack> result = new();
        for (int i = 0; i < parts; i++)
        {
            int size = baseSize;
            if (i == 0)
            {
                size += remainder;
            }
            result.Add(new ItemStack(Item, size));
        }
        return result;
    }

    public List<ItemStack> SplitWithOverflow()
    {
        return SplitByLimit(Item, Count, MaxSize);
    }

    public List<ItemStack> SplitWithOverflow(ItemStack other)
    {
        ArgumentNullException.ThrowIfNull(other);
        EnsureSameItem(other);
        return SplitByLimit(Item, Count + other.Count, MaxSize);
    }

    private static List<ItemStack> SplitByLimit(string item, int total, int max)
    {
        List<ItemStack> result = new();
        while (total > 0)
        {
            int size = Math.Min(total, max);
            result.Add(new ItemStack(item, size));
            total -= size;
        }
        return result;
    }

    public int CompareTo(ItemStack? other)
    {
        if (other is null)
        {
            return 1;
        }
        EnsureSameItem(other);
        return Count.CompareTo(other.Count);
    }

    public bool Equals(ItemStack? other)
    {
        if (other is null)
        {
            return false;
        }
        return IsSameItem(other) && Count == other.Count;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ItemStack);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(Item), Count);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}