namespace DrawingRemake
{
    public class Menu
    {
        private string MenuState = "Closed";

        public int currentSelected = 0;

        public void Open(string[] Options)
        {
            Console.Clear();

            bool ScrollHints = Options.Length > 5 ? true : false;
            int CurrentSelectedIndex = 0;

            int ButtonsOnScreen = Options.Length > 5 ? 5 : Options.Length;
            int Offset = Options.Length > 5 ? 9 : (Options.Length * 2) - 1;

            int WidestString = 0;
            for (int i = 0; i < Options.Length; i++)
            {
                WidestString = WidestString < Options[i].Length ? Options[i].Length : WidestString;
            }
            
            int[] StartCorner = [0, 0];
            StartCorner = [(Console.WindowWidth / 2) - ((WidestString + 4) / 2) + 1, (Console.WindowHeight / 2) - Offset];

            int space1;
            int space2;
            if (ScrollHints)
            {
                Console.SetCursorPosition(Console.WindowWidth / 2, StartCorner[1] - 2);
                Console.Write('▲');
            }
            for (int i = 0; i < ButtonsOnScreen; i++)
            {
                if (WidestString % 2 == 0 && Options[i].Length % 2 == 0)
                {
                    space1 = (WidestString + 2 - Options[i].Length) / 2;
                    space2 = (WidestString + 2 - Options[i].Length) / 2;
                } 
                else
                {
                    space1 = (WidestString + 2 - Options[i].Length) / 2;
                    space2 = (WidestString + 3 - Options[i].Length) / 2;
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
            if (ScrollHints)
            {
                Console.SetCursorPosition(Console.WindowWidth / 2, Console.CursorTop + 2);
                Console.Write('▼');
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
            Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);

            // Window Settings END

            Menu MainMenu = new Menu();

            string[] MainMenuOptions = ["adavadv","hie","yo wsp","another one!","last one?","oh nmo", "ihjsmialt"];

            while (true)
            {
                string input = Console.ReadLine();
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
