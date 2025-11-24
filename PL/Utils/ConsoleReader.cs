namespace PL.Utils;

public static class ConsoleReader
{
    public static int ReadInt(string message)
    {
        Console.Write(message);
        while (true)
        {
            var s = Console.ReadLine();
            if (int.TryParse(s, out var v)) return v;
            Console.Write("Невірний ввід. Введіть ціле число: ");
        }
    }

    public static string ReadString(string message)
    {
        Console.Write(message);
        var s = Console.ReadLine();
        return string.IsNullOrWhiteSpace(s) ? "" : s.Trim();
    }

    public static decimal ReadDecimal(string message)
    {
        Console.Write(message);
        while (true)
        {
            var s = Console.ReadLine();
            if (decimal.TryParse(s, out var v)) return v;
            Console.Write("Невірний ввід. Введіть число (наприклад 1234.56): ");
        }
    }

    public static double ReadDouble(string message)
    {
        Console.Write(message);
        while (true)
        {
            var s = Console.ReadLine();
            if (double.TryParse(s, out var v)) return v;
            Console.Write("Невірний ввід. Введіть число: ");
        }
    }
}