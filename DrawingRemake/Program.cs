using System.Drawing;

namespace DrawingRemake
{
    public class Menu
    {
        

        public string Open(string[] Options)
        {
            Console.Clear();
            Console.CursorVisible = false;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;

            int WidestString = 0;
            int[] StartCorner = [0, 0];
            int CurrentSelectedIndex = 0;
            int space1 = 1;
            int space2 = 1;

            bool ScrollHints = Options.Length > 5 ? true : false;
            int NumberOfButtonsOnScreen = Options.Length > 5 ? 5 : Options.Length;
            List<string> ButtonsOnScreen = new List<string>();
            int ButtonHelpOffset = 0;
            

            for (int i = 0; i < Options.Length; i++)
            {
                WidestString = WidestString < Options[i].Length ? Options[i].Length : WidestString;
            }
            StartCorner = [(Console.WindowWidth / 2) - ((WidestString + 4) / 2) + 1, (Console.WindowHeight / 2) - (Options.Length > 5 ? 9 : (Options.Length * 2) - 1)];

            while (true)
            {
                ButtonsOnScreen = [];
                for (int i = 0; i < NumberOfButtonsOnScreen; i++)
                {
                    if (i + ButtonHelpOffset < Options.Length)
                    {
                        ButtonsOnScreen.Add(Options[i + ButtonHelpOffset]);
                    }
                    else
                    {
                        ButtonsOnScreen.Add(Options[Options.Length - (i + ButtonHelpOffset)]);
                    }
                }
                if (ScrollHints)
                {
                    Console.SetCursorPosition(Console.WindowWidth / 2, StartCorner[1] - 2);
                    Console.Write('▲');
                }
                for (int i = 0; i < ButtonsOnScreen.Count; i++)
                {
                    if (WidestString % 2 == 0 &&  ButtonsOnScreen[i].Length % 2 == 0)
                    {
                        space1 = (WidestString + 2 - ButtonsOnScreen[i].Length) / 2;
                        space2 = (WidestString + 2 - ButtonsOnScreen[i].Length) / 2;
                    }
                    else
                    {
                        space1 = (WidestString + 2 - ButtonsOnScreen[i].Length) / 2;
                        space2 = (WidestString + 3 - ButtonsOnScreen[i].Length) / 2;
                    }
                    Console.SetCursorPosition(StartCorner[0], StartCorner[1] + (i * 4));

                    Console.Write(i == CurrentSelectedIndex ? '▄' : '┌');
                    for (int i2 = 0; i2 < WidestString + 2; i2++)
                    {
                        Console.Write(i == CurrentSelectedIndex ? '▄' : "─");
                    }
                    Console.Write(i == CurrentSelectedIndex ? '▄' : '┐');


                    Console.SetCursorPosition(StartCorner[0], StartCorner[1] + 1 + (i * 4));

                    Console.Write(i == CurrentSelectedIndex ? '█' : '│');
                    for (int i2 = 0; i2 < space1; i2++)
                    {
                        Console.Write(i == CurrentSelectedIndex ? '█' : ' ');
                    }
                    if (i == CurrentSelectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    Console.Write(ButtonsOnScreen[i]);
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    for (int i2 = 0; i2 < space2; i2++)
                    {
                        Console.Write(i == CurrentSelectedIndex ? '█' : ' ');
                    }
                    Console.Write(i == CurrentSelectedIndex ? '█' : '│');

                    Console.SetCursorPosition(StartCorner[0], StartCorner[1] + 2 + (i * 4));

                    Console.Write(i == CurrentSelectedIndex ? '▀' : '└');
                    for (int i2 = 0; i2 < WidestString + 2; i2++)
                    {
                        Console.Write(i == CurrentSelectedIndex ? '▀' : "─");
                    } 
                    Console.Write(i == CurrentSelectedIndex ? '▀' : '┘');
                }
                if (ScrollHints)
                {
                    Console.SetCursorPosition(Console.WindowWidth / 2, Console.CursorTop + 2);
                    Console.Write('▼');
                }
                ConsoleKey PressedKey = Console.ReadKey(true).Key;
                switch (PressedKey)
                {
                    case ConsoleKey.DownArrow:
                        if (CurrentSelectedIndex == Options.Length)
                        {
                            ButtonHelpOffset = 0;
                            CurrentSelectedIndex = 0;
                        }
                        else
                        {
                            CurrentSelectedIndex++;
                            ButtonHelpOffset++;
                        }
                        break;
                    case ConsoleKey.UpArrow:
                        if (CurrentSelectedIndex == 0)
                        {
                            ButtonHelpOffset = Options.Length;
                            CurrentSelectedIndex = Options.Length;
                        }
                        else
                        {
                            CurrentSelectedIndex--;
                            ButtonHelpOffset--;
                        }
                        break;
                    case ConsoleKey.Enter:
                        return Options[CurrentSelectedIndex];
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Window Settings
            Console.Title = "Drawing";
            Console.WindowHeight = Console.LargestWindowHeight / 2;
            Console.WindowWidth = Console.LargestWindowWidth / 2;
            Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);
            // Window Settings END

            Menu MainMenu = new Menu();

            string[] MainMenuOptions = ["egy","ketto","harom","negy", "ot", "hat", "het"];

            while (true)
            {
                string input = Console.ReadLine();
                switch (input)
                {
                    case "open":
                        MainMenu.Open(MainMenuOptions);
                        break;
                }
            }

        }
    }
}
