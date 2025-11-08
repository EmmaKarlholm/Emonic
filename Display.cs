namespace Emonic
{
    /// <summary>
    /// Displays various screens.
    /// </summary>
    public class Display
    {
        /// <summary>
        /// Shows error message to the user on screen without crashing the application.
        /// </summary>
        /// <param name="message">The error message to be displayed</param>
        [Obsolete("Use Error instead. This method will be kept, but Error only has more functionality.")]
        public static void ErrorMessage(string message)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("ERROR:");
            Console.ResetColor();
            Console.Write($"  {message}\n");
            Pause();
        }
        
        /// <summary>
        /// Shows error message to the user on screen. Let the application exit with error code or not.
        /// </summary>
        /// <param name="message">The message to be displayed</param>
        /// <param name="exitAfter">Whether the application should exit afterwards</param>
        public static void Error(string message, bool exitAfter)
        {
            Console.SetCursorPosition(0, 0);
            #pragma warning disable CS0618
            ErrorMessage(message);
            #pragma warning restore CS0618

            if (exitAfter)
            {
                Environment.Exit(1);
            }

        }

        /// <summary>
        /// Properly sleeps the current thread, blocking user from buffering inputs.
        /// </summary>
        /// <param name="milliseconds">How long to sleep in milliseconds</param>
        public static void Wait(int milliseconds)
        {
            Thread.Sleep(milliseconds);
            while (Console.KeyAvailable)
            { 
                Console.ReadKey(true);
            }
        }

        /// <summary>
        /// Prompts user for keyboard input before code execution continues.
        /// </summary>
        public static void Pause()
        {
            Console.WriteLine("\n\tPress any key . . .");
            Console.ReadKey();
        }
    }
}
