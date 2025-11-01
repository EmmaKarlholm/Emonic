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
