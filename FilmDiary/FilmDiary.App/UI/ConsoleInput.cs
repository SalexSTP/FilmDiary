using System.Text;

namespace FilmDiary.App.UI;

internal static class ConsoleInput
{
    public static bool IsInteractive
    {
        get
        {
            return !Console.IsInputRedirected && !Console.IsOutputRedirected;
        }
    }

    public static void ClearScreen()
    {
        if (IsInteractive)
        {
            Console.Write("\u001b[H\u001b[2J\u001b[3J");
        }
    }

    public static int? Select(string heading, IReadOnlyList<string> options)
    {
        Console.WriteLine();
        Console.WriteLine(heading);

        if (!IsInteractive)
        {
            for (int index = 0; index < options.Count; index++)
            {
                Console.WriteLine($"{index + 1}. {options[index]}");
            }

            int choice = ReadNumber("Въведете номер на опция (0 за назад):", 0, options.Count);
            if (choice == 0)
            {
                return null;
            }

            return choice - 1;
        }

        Console.WriteLine("↑/↓ Избор    Enter Потвърди    Esc Назад");
        int selected = 0;
        DrawOptions(options, selected);
        int firstRow = Console.CursorTop - options.Count;

        while (true)
        {
            switch (Console.ReadKey(intercept: true).Key)
            {
                case ConsoleKey.UpArrow:
                    selected--;
                    break;
                case ConsoleKey.DownArrow:
                    selected++;
                    break;
                case ConsoleKey.Enter:
                    return selected;
                case ConsoleKey.Escape:
                    return null;
                default:
                    continue;
            }

            if (selected < 0)
            {
                selected = options.Count - 1;
            }
            else if (selected == options.Count)
            {
                selected = 0;
            }

            Console.SetCursorPosition(0, firstRow);
            DrawOptions(options, selected);
        }
    }

    public static string ReadText(string prompt)
    {
        Console.WriteLine(prompt);
        string? text = Console.ReadLine();
        if (text == null)
        {
            throw new EndOfStreamException();
        }

        return text;
    }

    public static int ReadNumber(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            string input = ReadText(prompt);
            if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine($"Въведете цяло число от {minimum} до {maximum}.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        if (!IsInteractive)
        {
            return ReadText(prompt);
        }

        Console.WriteLine(prompt);
        StringBuilder password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }

    private static void DrawOptions(IReadOnlyList<string> options, int selected)
    {
        for (int index = 0; index < options.Count; index++)
        {
            string marker = " ";
            if (index == selected)
            {
                marker = ">";
            }

            Console.WriteLine($"  {marker} {options[index]}");
        }
    }
}
