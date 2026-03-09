using System;
using System.IO;

if (args.Length == 0)
{
    Console.WriteLine("ChildWorker: No arguments provided.");
    return 1;
}

if (args.Length == 3 && double.TryParse(args[0], out double n1) && double.TryParse(args[1], out double n2))
{
    string op = args[2];
    double result = op switch
    {
        "+" => n1 + n2,
        "-" => n1 - n2,
        "*" => n1 * n2,
        "/" => n2 != 0 ? n1 / n2 : 0,
        _ => 0
    };

    Console.WriteLine($"[Child] Received: {n1}, {n2}, Op: {op}");
    Console.WriteLine($"[Child] Result: {result}");
    return 100;
}

if (args.Length == 2)
{
    string path = args[0];
    string word = args[1];

    if (File.Exists(path))
    {
        string content = File.ReadAllText(path);
        int count = (content.Length - content.Replace(word, "").Length) / word.Length;

        Console.WriteLine($"[Child] File: {path}");
        Console.WriteLine($"[Child] Searching for: '{word}'");
        Console.WriteLine($"[Child] Count: {count}");
        return 200;
    }
    else
    {
        Console.WriteLine($"[Child] Error: File {path} not found.");
        return 404;
    }
}

return 0;




