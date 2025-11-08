namespace Emonic
{
    /// <summary>
    /// Class which handles ANSI colour code output to the console.
    /// </summary>
    internal static class ColourManager
    {
        /// <summary>
        /// Sets the console's foreground ANSI colour directly.
        /// </summary>
        /// <param name="choice">Enum representing a colour</param>
        public static void Set(Emonicnums.ColourFG choice)
        {
            string colour = Return(choice);
            Console.Write(colour);
        }

        /// <summary>
        /// Sets the console's background ANSI colour directly.
        /// </summary>
        /// <param name="choice">Enum representing a colour</param>
        public static void Set(Emonicnums.ColourBG choice)
        {
            string colour = Return(choice);
            Console.Write(colour);
        }

        /// <summary>
        /// Returns the requested foreground ANSI colour code.
        /// </summary>
        /// <param name="choice">Enum representing a colour</param>
        /// <returns>ANSI colour code as string</returns>
        public static string Return(Emonicnums.ColourFG choice)
        {
            switch (choice)
            {
                case Emonicnums.ColourFG.None:
                    return string.Empty;

                case Emonicnums.ColourFG.Reset:
                    return "\u001b[39m";

                case Emonicnums.ColourFG.Black:
                    return "\u001b[30m";

                case Emonicnums.ColourFG.BlackBright:
                    return "\u001b[90m";

                case Emonicnums.ColourFG.Blue:
                    return "\u001b[34m";

                case Emonicnums.ColourFG.BlueBright:
                    return "\u001b[94m";

                case Emonicnums.ColourFG.Cyan:
                    return "\u001b[36m";

                case Emonicnums.ColourFG.CyanBright:
                    return "\u001b[96m";

                case Emonicnums.ColourFG.Green:
                    return "\u001b[32m";

                case Emonicnums.ColourFG.GreenBright:
                    return "\u001b[92m";

                case Emonicnums.ColourFG.Magenta:
                    return "\u001b[35m";

                case Emonicnums.ColourFG.MagentaBright:
                    return "\u001b[95m";

                case Emonicnums.ColourFG.Red:
                    return "\u001b[31m";

                case Emonicnums.ColourFG.RedBright:
                    return "\u001b[91m";

                case Emonicnums.ColourFG.White:
                    return "\u001b[37m";

                case Emonicnums.ColourFG.WhiteBright:
                    return "\u001b[97m";

                case Emonicnums.ColourFG.Yellow:
                    return "\u001b[33m";

                case Emonicnums.ColourFG.YellowBright:
                    return "\u001b[93m";

                default: // Same as ColourFG.Reset
                    return "\u001b[39m";
            }
        }

        /// <summary>
        /// Returns the requested background ANSI colour code.
        /// </summary>
        /// <param name="choice">Enum representing a colour</param>
        /// <returns>ANSI colour code as string</returns>
        public static string Return(Emonicnums.ColourBG choice)
        {
            switch (choice)
            {
                case Emonicnums.ColourBG.None:
                    return string.Empty;

                case Emonicnums.ColourBG.Reset:
                    return "\u001b[49m";

                case Emonicnums.ColourBG.Black:
                    return "\u001b[40m";

                case Emonicnums.ColourBG.BlackBright:
                    return "\u001b[100m";

                case Emonicnums.ColourBG.Blue:
                    return "\u001b[44m";

                case Emonicnums.ColourBG.BlueBright:
                    return "\u001b[104m";

                case Emonicnums.ColourBG.Cyan:
                    return "\u001b[46m";

                case Emonicnums.ColourBG.CyanBright:
                    return "\u001b[106m";

                case Emonicnums.ColourBG.Green:
                    return "\u001b[42m";

                case Emonicnums.ColourBG.GreenBright:
                    return "\u001b[102m";

                case Emonicnums.ColourBG.Magenta:
                    return "\u001b[45m";

                case Emonicnums.ColourBG.MagentaBright:
                    return "\u001b[105m";

                case Emonicnums.ColourBG.Red:
                    return "\u001b[41m";

                case Emonicnums.ColourBG.RedBright:
                    return "\u001b[101m";

                case Emonicnums.ColourBG.White:
                    return "\u001b[47m";

                case Emonicnums.ColourBG.WhiteBright:
                    return "\u001b[107m";

                case Emonicnums.ColourBG.Yellow:
                    return "\u001b[43m";

                case Emonicnums.ColourBG.YellowBright:
                    return "\u001b[103m";

                default: // Same as ColourBG.Reset
                    return "\u001b[49m";
            }
        }

        /// <summary>
        /// Directly prints coloured text on screen, resetting afterwards.
        /// </summary>
        /// <param name="text">Text to be printed on screen</param>
        /// <param name="foreground">Foreground colour. Default is reset</param>
        /// <param name="background">Background colour. Default is reset</param>
        public static void Write(string text, Emonicnums.ColourFG foreground = Emonicnums.ColourFG.None, Emonicnums.ColourBG background = Emonicnums.ColourBG.None)
        {
            string colourFG = Return(foreground);
            string colourBG = Return(background);

            string resetFG = string.Empty;
            if (foreground == Emonicnums.ColourFG.None)
            {
                resetFG = Return(Emonicnums.ColourFG.None);
            }
            else
            {
                resetFG = Return(Emonicnums.ColourFG.Reset);

            }

            string resetBG = string.Empty;
            if (background == Emonicnums.ColourBG.None)
            {
                resetBG = Return(Emonicnums.ColourBG.None);
            }
            else
            {
                resetBG = Return(Emonicnums.ColourBG.Reset);
            }
            Console.Write($"{colourFG}{colourBG}{text}{resetFG}{resetBG}");
        }
    }
}
