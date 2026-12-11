using System.Text;
using lab_1_sem_11;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

List<ItemStack> stacks = LoadStacks("stacks.txt");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Создать стопку");
    Console.WriteLine("2 - Объединить стопки");
    Console.WriteLine("3 - Разделить стопку");
    Console.WriteLine("4 - Сравнить стопки");
    Console.WriteLine("5 - Показать все стопки");
    Console.WriteLine("0 - Выход");
    Console.Write("> ");

    string? choice = Console.ReadLine();
    if (choice is null || choice.Trim() == "0")
    {
        break;
    }

    try
    {
        switch (choice.Trim())
        {
            case "1":
                CreateStack();
                break;
            case "2":
                MergeStacks();
                break;
            case "3":
                SplitStack();
                break;
            case "4":
                CompareStacks();
                break;
            case "5":
                ShowStacks();
                break;
            default:
                Console.WriteLine("Неизвестная команда");
                break;
        }
    }
    catch (Exception e) when (e is ArgumentException or InvalidOperationException or FormatException)
    {
        Console.WriteLine($"Ошибка: {e.Message}");
    }
}

List<ItemStack> LoadStacks(string path)
{
    List<ItemStack> result = new();
    if (!File.Exists(path))
    {
        Console.WriteLine($"Файл {path} не найден, начинаем с пустого инвентаря");
        return result;
    }

    foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            continue;
        }
        try
        {
            result.Add(ItemStack.Parse(line));
        }
        catch (Exception e) when (e is ArgumentException or FormatException)
        {
            Console.WriteLine($"Строка пропущена: {e.Message}");
        }
    }
    return result;
}

int ReadInt(string prompt)
{
    Console.Write(prompt);
    string? text = Console.ReadLine();
    if (!int.TryParse(text, out int value))
    {
        throw new FormatException("Нужно ввести целое число");
    }
    return value;
}

int ReadIndex(string prompt)
{
    if (stacks.Count == 0)
    {
        throw new InvalidOperationException("Инвентарь пуст");
    }
    int number = ReadInt(prompt);
    if (number < 1 || number > stacks.Count)
    {
        throw new ArgumentException($"Номер стопки должен быть от 1 до {stacks.Count}");
    }
    return number - 1;
}

void ShowStacks()
{
    if (stacks.Count == 0)
    {
        Console.WriteLine("Инвентарь пуст");
        return;
    }
    for (int i = 0; i < stacks.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {stacks[i]}");
    }
}

void CreateStack()
{
    Console.Write("Предмет: ");
    string item = Console.ReadLine() ?? "";
    int count = ReadInt("Количество: ");
    ItemStack stack = new ItemStack(item, count);
    List<ItemStack> created = stack.SplitWithOverflow();
    stacks.AddRange(created);

    if (created.Count == 1)
    {
        Console.WriteLine($"Создана стопка: {created[0]}");
        return;
    }

    Console.WriteLine($"Максимум для предмета: {stack.MaxSize}, количество не поместилось в одну стопку. Создано стопок: {created.Count}");
    foreach (ItemStack part in created)
    {
        Console.WriteLine(part);
    }
}

void MergeStacks()
{
    ShowStacks();
    int first = ReadIndex("Номер первой стопки: ");
    int second = ReadIndex("Номер второй стопки: ");
    if (first == second)
    {
        throw new InvalidOperationException("Нужно выбрать две разные стопки");
    }

    List<ItemStack> merged = stacks[first].SplitWithOverflow(stacks[second]);

    int firstPos = Math.Min(first, second);
    stacks.RemoveAt(Math.Max(first, second));
    stacks.RemoveAt(firstPos);
    stacks.InsertRange(firstPos, merged);

    Console.WriteLine("Результат:");
    foreach (ItemStack stack in merged)
    {
        Console.WriteLine(stack);
    }
}

void SplitStack()
{
    ShowStacks();
    int index = ReadIndex("Номер стопки: ");
    int parts = ReadInt("На сколько частей разделить: ");

    List<ItemStack> result = stacks[index].Split(parts);
    stacks.RemoveAt(index);
    stacks.InsertRange(index, result);

    Console.WriteLine("Результат:");
    foreach (ItemStack stack in result)
    {
        Console.WriteLine(stack);
    }
}

void CompareStacks()
{
    ShowStacks();
    int first = ReadIndex("Номер первой стопки: ");
    int second = ReadIndex("Номер второй стопки: ");
    ItemStack a = stacks[first];
    ItemStack b = stacks[second];

    if (a == b)
    {
        Console.WriteLine("Стопки равны");
    }
    else
    {
        Console.WriteLine("Стопки не равны");
    }

    if (a.IsSameItem(b))
    {
        if (a > b)
        {
            Console.WriteLine($"В первой стопке больше предметов ({a.Count} > {b.Count})");
        }
        else if (a < b)
        {
            Console.WriteLine($"Во второй стопке больше предметов ({a.Count} < {b.Count})");
        }
    }
    else
    {
        Console.WriteLine("Стопки разных предметов, по количеству их сравнивать нельзя");
    }
}