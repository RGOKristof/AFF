using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DrawingRemake
{
    public class Menu
    {
        private string MenuState = "Closed";

        public int currentSelected = 0;

        public void Open(string[] Options)
        {
            Console.Clear();
            int WidestString = 0;
            int[] StartCorner = [0, 0];
            int Offset = 1;
            bool ScrollHints = false;

            for (int i = 0; i < Options.Length; i++)
            {
                WidestString = WidestString < Options[i].Length ? Options[i].Length : WidestString;
            }
            Offset = Options.Length > 5 ? 9 : (Options.Length * 2) - 1;
            StartCorner = [(Console.WindowWidth / 2) - ((WidestString + 4) / 2), (Console.WindowHeight / 2) - Offset];
            
            for (int i = 0; i < Options.Length; i++)
            {
                int space = (WidestString + 2 - Options[i].Length) / 2 ;
                int space1 = space ;
                int space2 = space ;
                if (WidestString % 2 == 0 && Options[i].Length % 2 == 0)
                {
                    space2++;
                }
                Console.SetCursorPosition(StartCorner[0], StartCorner[1] + (i * 4));

                Console.Write('┌');
                for (int i2 = 0; i2 < WidestString + 2; i2++)
                {
                    Console.Write("─");
                }
                Console.Write('┐');
                

                Console.SetCursorPosition(StartCorner[0], StartCorner[1] + 1 + (i * 4));

                Console.Write('│');
                for (int i2 = 0; i2 < space1; i2++)
                {
                    Console.Write(' ');
                }
                Console.Write(Options[i]);
                for (int i2 = 0; i2 < space2; i2++)
                {
                    Console.Write(' ');
                }
                Console.Write('│');

                Console.SetCursorPosition(StartCorner[0], StartCorner[1] + 2 + (i * 4));

                Console.Write('└');
                for (int i2 = 0; i2 < WidestString + 2; i2++)
                {
                    Console.Write("─");
                }
                Console.Write('┘');
           }

            MenuState = "Open";
        }
        public void Close()
        {
            MenuState = "Closed";
        }
        public string GetStatus()
        {
            return MenuState;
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
            Console.SetBufferSize(Console.WindowWidth,Console.WindowHeight);

            // Window Settings END

            Menu MainMenu = new Menu();

            string[] MainMenuOptions = ["acas", "asasasasas", "aebs", "awzrcsp"];

            while (true)
            {
                string input =  Console.ReadLine();
                switch (input)
                {
                    case "close":
                        MainMenu.Close();
                        break;
                    case "open":
                        MainMenu.Open(MainMenuOptions);
                        break;
                    case "status":
                        Console.WriteLine(MainMenu.GetStatus());
                        break;
                }
            }
            
        }
    }
}
