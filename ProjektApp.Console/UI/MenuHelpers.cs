namespace ProjektApp.ConsoleApp.UI;

public static class MenuHelpers
{
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int? ReadInt(string prompt, bool allowEmpty = false)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (allowEmpty && string.IsNullOrWhiteSpace(value)) return null;
        return int.TryParse(value, out var result) ? result : null;
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Naciśnij Enter, aby kontynuować...");
        Console.ReadLine();
    }

    public static void InvalidChoice()
    {
        Console.WriteLine("Nieznana opcja.");
        Pause();
    }
}
