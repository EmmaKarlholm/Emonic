using Emonic;
using System;
using System.Collections.Generic;
using System.Text;
using static Emonic.Emonicnums;


namespace Emonic
{
    /// <summary>
    /// A Better menu than the original Menu(), allowing you to run any method.
    /// </summary>
    public class BetterMenu
    {
        private List<MenuOption> MenuOptions;
        private int CurrentIndex = 0;
        private int OldIndex = 0;
        private int Width = 0;
        private bool PrepareScreenUpdate = false;

        /// <summary>
        /// A Better menu than the original Menu(), allowing you to run any method.
        /// </summary>
        public BetterMenu()
        {
            MenuOptions = new List<MenuOption>();
        }

        /// <summary>
        /// Starts execution of the newly created 
        /// </summary>
        public void Start()
        {
            int originX = Console.CursorLeft;
            int originY = Console.CursorTop;
            CurrentIndex = 0;
            OldIndex = 0;

            if (originY + MenuOptions.Count > Console.WindowHeight)
            {
                // Windows terminals do not have their defaults changed when a program
                // changes the terminal size. This cannot be assumed of terminals running
                // on other OSes. It also cannot be assumed of non-Microsoft terminals
                // running on Windows, but that is a sacrifice I'm willing to make.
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
                    case ConsoleKey.F:
                    case ConsoleKey.E:
                        if (MenuOptions.Count == 0)
                        {
                            Display.Error("Attempted to activate menu option when menu is empty.", true);
                        }
                        MenuOptions[CurrentIndex].Execute();
                        return;

                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        Scroll(UpOrDown.Up);
                        break;

                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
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

        /// <summary>
        /// Adds another menu option to the menu.
        /// </summary>
        /// <param name="option"></param>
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


    /// <summary>
    /// A menu option to be used inside a BetterMenu.
    /// </summary>
    public class MenuOption
    {
        /// <summary>
        /// The text on the menu option.
        /// </summary>
        public string Label { get; }
        private readonly Action _action;

        /// <summary>
        /// Constructs a new menu option to be used inside a BetterMenu.
        /// </summary>
        /// <param name="label">The text on the menu option.</param>
        /// <param name="menuAction">What happens when the user presses the button</param>
        public MenuOption(string label, Action menuAction)
        {
            Label = label;
            _action = menuAction;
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


        internal void Execute()
        {
            _action.Invoke();
        }
    }
}