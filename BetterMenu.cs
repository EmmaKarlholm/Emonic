using System;
using System.Collections.Generic;
using System.Text;

namespace BetterMenu
{
    internal class BetterMenu
    {
        private List<MenuOption> MenuOptions;
        private int CurrentIndex = 0;
        private int OldIndex = 0;
        private int Width = 0;
        private bool PrepareScreenUpdate = false;

        public BetterMenu()
        {
            MenuOptions = new List<MenuOption>();
        }


        public void Start()
        {
            int originX = Console.CursorLeft;
            int originY = Console.CursorTop;
            if (originY + MenuOptions.Count > Console.WindowHeight)
            {
                #if WINDOWS
                    Console.WindowHeight = originY + MenuOptions.Count;
                #endif
            }

            Console.CursorVisible = false;

            for (int i = 0; i < MenuOptions.Count; i++)
            {
                MenuOptions[i].Render(false, originX, originY + i, Width);
            }

            Console.SetCursorPosition(originX, originY);
            MenuOptions[0].Render(true, originX, originY, Width);
            Console.SetCursorPosition(originX, originY);

            while (true)
            {
                Console.CursorVisible = false;
                ConsoleKeyInfo pressed = Console.ReadKey(true);
                switch (pressed.Key)
                {
                    case ConsoleKey.Enter:
                        MenuOptions[CurrentIndex].Execute();
                        break;

                    case ConsoleKey.UpArrow:
                        Scroll(UpOrDown.Up);
                        break;

                    case ConsoleKey.DownArrow:
                        Scroll(UpOrDown.Down);
                        break;
                }

                if (PrepareScreenUpdate)
                {
                    if (OldIndex >= 0)
                    {
                        MenuOptions[OldIndex].Render(false, originX, originY + OldIndex, Width);
                    }
                    MenuOptions[CurrentIndex].Render(true, originX, originY + CurrentIndex, Width);
                }
                OldIndex = CurrentIndex;

                PrepareScreenUpdate = false;
            }




        }

        public void AddOption(MenuOption option)
        {
            MenuOptions.Add(option);
            if (MenuOptions[MenuOptions.Count-1].Label.Length > Width)
            {
                Width = MenuOptions[MenuOptions.Count-1].Label.Length;
            }
        }

        private void Scroll(UpOrDown direction)
        {
            {
                if (direction == UpOrDown.Up && CurrentIndex > 0)
                {
                    CurrentIndex--;
                    PrepareScreenUpdate = true;
                }
                else if (direction == UpOrDown.Down && CurrentIndex < MenuOptions.Count - 1)
                {
                    CurrentIndex++;
                    PrepareScreenUpdate = true;
                }
            }
        }
    }

    internal enum UpOrDown
    {
        Up,
        Down
    }
}


internal class MenuOption
{
    internal string Label;
    private Action MenuAction;

    public MenuOption(string label, Action menuAction)
    {
        Label = label;
        MenuAction = menuAction;
    }


    private void DrawBackground(int width)
    {
        Console.Write(new string(' ', width + 2));
    }

    internal void Render(bool isFocused, int x, int y, int width)
    {
        Console.SetCursorPosition(x, y);
        if (isFocused)
        {
            DisplayFocus(true);
            DrawBackground(width);
            Console.SetCursorPosition(x, y);
            Console.Write($" {Label}");
            DisplayFocus(false);
        }
        else
        {
            DrawBackground(width);
            Console.SetCursorPosition(x, y);
            Console.Write($" {Label}");
        }
    }


    private void DisplayFocus(bool isFocused)
    {
        if (isFocused)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
        }
        else
        {
            Console.ResetColor();
        }
    }

    public void Execute()
    {
        MenuAction.Invoke();
    }
}
