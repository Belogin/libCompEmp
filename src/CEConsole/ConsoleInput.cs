namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите корректное целое число.");
            Console.Write(prompt);
        }

        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (input)
            {
                case "y":
                case "yes":
                case "да":
                case "д":
                    return true;
                case "n":
                case "no":
                case "нет":
                case "н":
                    return false;
                default:
                    Console.WriteLine("Введите y/n (или да/нет).");
                    break;
            }
        }
    }
}
