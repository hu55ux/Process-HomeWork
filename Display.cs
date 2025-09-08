namespace Lesson1;

public static class Display
{
    public static int DisplayMenu()
    {
        List<string> choices = new List<string>()
        {
            "Get List all Process",
            "Start process by Name",
            "Kill process by Id",
            "Kill processes by Name",
            "Add Black list",
            "Remove from Black list",
            "Exit"
        };
        int choice = 0;

        while (true)
        {

            Console.Clear();
            Console.WriteLine("Use arrow keys to navigate and Enter to select.\n");

            for (int i = 0; i < choices.Count; i++)
            {
                if (i == choice)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{i + 1}. {choices[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"{i + 1}. {choices[i]}");
                }
                Console.ResetColor();
            }
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.UpArrow:
                    choice = (choice == 0) ? choices.Count - 1 : choice - 1;
                    break;
                case ConsoleKey.DownArrow:
                    choice = (choice == choices.Count - 1) ? 0 : choice + 1;
                    break;
                case ConsoleKey.Enter:
                    Console.Clear();
                    Console.WriteLine($"You selected: {choices[choice]}");
                    return choice + 1;
                default:
                    break;
            }
        }
    }
}
