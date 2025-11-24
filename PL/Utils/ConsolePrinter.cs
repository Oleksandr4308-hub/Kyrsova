using BLL.Models;

namespace PL.Utils;

public static class ConsolePrinter
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine("\n========================");
        Console.WriteLine(title);
        Console.WriteLine("========================\n");
    }

    public static void PrintEntity<T>(T entity)
    {
        Console.WriteLine(entity?.ToString());
    }

    public static void PrintList<T>(IEnumerable<T> items)
    {
        foreach (var item in items)
            Console.WriteLine(item?.ToString());
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }
}