using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Emonic.Enums;

namespace Emonic.classes.imported
{
    internal class DrawText
    {
        /// <summary>
        /// Draws arbitrary text on arbitrary parts of the screen.
        /// </summary>
        /// <param name="text">Text to be written</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public static void Here(string text, int x, int y)
        {
            int oldX = Console.CursorLeft;
            int oldY = Console.CursorTop;
            x = ClampToScreen(x, Direction.Horizontal);
            y = ClampToScreen(y, Direction.Vertical);
            Console.SetCursorPosition(x, y);
            Console.Write(text);
            Console.SetCursorPosition(oldX, oldY);
        }

        /// <summary>
        /// Draws ASCII art from a separate file. 
        /// </summary>
        /// <param name="fileName">Path to file</param>
        public static void ASCII(string fileName)
        {
            if (File.Exists(fileName))
            {
                string artwork = File.ReadAllText(fileName);
                Console.WriteLine(artwork);
            }
            else
            {
                Display.ErrorMessage($"Could not find file \"${fileName}\"!");
                Environment.Exit(1);
            }
        }


        /// <summary>
        /// Draws ASCII art from a separate file at specific point. 
        /// </summary>
        /// <param name="fileName">Path to file</param>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public static void ASCIIHere(string fileName, int x, int y)
        {
            if (File.Exists(fileName))
            {
                string artwork = File.ReadAllText(fileName);
                Console.SetCursorPosition(x, y);
                Console.Write(artwork);
            }
            else
            {
                Display.ErrorMessage($"Could not find file \"${fileName}\"!");
                Environment.Exit(1);
            }
        }


        /// <summary>
        /// Draws an ASCII box at the defined coordinates.
        /// </summary>
        /// <param name="boxType">What type of border you wish to draw.</param>
        /// <param name="topLeftX">X character coordinate of the top left corner.</param>
        /// <param name="topLeftY">Y character coordinate of the top left corner.</param>
        /// <param name="topRightX">X character coordinate of the top left corner.</param>
        /// <param name="topRightY">Y character coordinate of the top right corner.</param>
        /// <param name="bottomLeftX">X character coordinate of the top left corner.</param>
        /// <param name="bottomLeftY">Y character coordinate of the bottom left corner.</param>
        /// <param name="bottomRightX">X character coordinate of the top left corner.</param>
        /// <param name="bottomRightY">Y character coordinate of the bottom right corner.</param>
        public static void Box(BoxType boxType, int topLeftX, int topLeftY,
                                                int topRightX, int topRightY,
                                                int bottomLeftX, int bottomLeftY,
                                                int bottomRightX, int bottomRightY)
        {
            int oldX = Console.CursorLeft;
            int oldY = Console.CursorTop;

            topLeftX = ClampToScreen(topLeftX, Direction.Horizontal);
            topLeftY = ClampToScreen(topLeftY, Direction.Vertical);
            topRightX = ClampToScreen(topRightX, Direction.Horizontal);
            topRightY = ClampToScreen(topRightY, Direction.Vertical);
            bottomLeftX = ClampToScreen(bottomLeftX, Direction.Horizontal);
            bottomLeftY = ClampToScreen(bottomLeftY, Direction.Vertical);
            bottomRightX = ClampToScreen(bottomRightX, Direction.Horizontal);
            bottomRightY = ClampToScreen(bottomRightY, Direction.Vertical);

            char[] borderChars = BoxSelection(boxType);

            // Draw the top border, left to right
            Console.SetCursorPosition(topLeftX, topLeftY);
            Console.Write(borderChars[0]);
            for (int i = topLeftX + 1; i < topRightX; i++)
            {
                Console.SetCursorPosition(i, topLeftY);
                Console.Write(borderChars[4]);
            }
            Console.SetCursorPosition(topRightX, topRightY);
            Console.Write(borderChars[1]);

            // Draw the vertical borders, top to down
            for (int i = topLeftY + 1; i < bottomLeftY; i++)
            {
                Console.SetCursorPosition(topLeftX, i);
                Console.Write(borderChars[5]);
                Console.SetCursorPosition(topRightX, i);
                Console.Write(borderChars[5]);
            }

            // Draw the bottom border, left to right
            Console.SetCursorPosition(bottomLeftX, bottomLeftY);
            Console.Write(borderChars[2]);
            for (int i = bottomLeftX + 1; i < bottomRightX; i++)
            {
                Console.SetCursorPosition(i, bottomLeftY);
                Console.Write(borderChars[4]);
            }
            Console.SetCursorPosition(bottomRightX, bottomRightY);
            Console.Write(borderChars[3]);

            Console.SetCursorPosition(oldX, oldY);
        }

        private static char[] BoxSelection(BoxType boxType)
        {
            switch (boxType)
            {
                case BoxType.Basic:
                    return new char[] { '┌', '┐', '└', '┘', '─', '│' };

                case BoxType.Strong:
                    return new char[] { '┏', '┓', '┗', '┛', '━', '┃' };

                case BoxType.Double:
                    return new char[] { '╔', '╗', '╚', '╝', '═', '║' };

                case BoxType.DoubleHorizontal:
                    return new char[] { '╒', '╕', '╘', '╛', '═', '│' };

                case BoxType.DoubleVertical:
                    return new char[] { '╓', '╖', '╙', '╜', '─', '║' };

                case BoxType.Dotted:
                    return new char[] { '┌', '┐', '└', '┘', '·', '│' };

                case BoxType.Round:
                    return new char[] { '╭', '╮', '╰', '╯', '─', '│' };

                default:
                    return new char[] { '┌', '┐', '└', '┘', '─', '│' };
            }
        }




        private static int ClampToScreen(int axis, Direction direction)
        {

            if (direction == Direction.Horizontal)
            {
                return Math.Clamp(axis, 0, Console.WindowWidth - 1);
            }
            else
            {
                return Math.Clamp(axis, 0, Console.WindowHeight - 1);
            }

        }
    }
}

