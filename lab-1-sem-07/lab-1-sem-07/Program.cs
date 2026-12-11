using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class Program
{
    private static void Main()
    {
        try
        {
            string[] lines = File.ReadAllLines("tree.txt");
            var root = TreeParser.Parse(lines);
            string result = TreeParser.Print(root);
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
        }
        
        Console.ReadLine();
    }
}

public static class TreeParser
{
    public class Node
    {
        public string Name { get; set; } = string.Empty;
        public List<Node> Children { get; set; } = new List<Node>();
    }

    public static Node Parse(string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            return new Node();
        }

        int index = 0;
        var root = new Node { Name = lines[index++].Trim() };
        ParseChildren(lines, ref index, root);
        return root;
    }

    private static void ParseChildren(string[] lines, ref int index, Node parent)
    {
        while (index < lines.Length)
        {
            string line = lines[index].Trim();
            index++;

            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            if (line == "END")
            {
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                var child = new Node { Name = line.Substring(6).Trim() };
                parent.Children.Add(child);
                ParseChildren(lines, ref index, child);
            }
        }
    }

    public static string Print(Node root)
    {
        if (root == null) return string.Empty;

        var output = new StringBuilder();
        output.AppendLine($"{root.Name} ({root.Children.Count})");
        BuildOutput(root.Children, "", output);
        
        return output.ToString().TrimEnd('\r', '\n');
    }

    private static void BuildOutput(List<Node> children, string indent, StringBuilder output)
    {
        for (int i = 0; i < children.Count; i++)
        {
            bool isLast = (i == children.Count - 1);
            string prefix = isLast ? "└─" : "├─";
            
            output.AppendLine($"{indent}{prefix}{children[i].Name} ({children[i].Children.Count})");
            
            string newIndent = indent + (isLast ? "  " : "│ ");
            BuildOutput(children[i].Children, newIndent, output);
        }
    }
}