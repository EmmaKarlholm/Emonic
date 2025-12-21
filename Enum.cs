namespace Emonic
{
    /// <summary>
    /// Public Emonic enums.
    /// </summary>
    public class Emonicnums
    {
        /// <summary>
        /// Reference of which kind of box is desired.
        /// </summary>
        public enum BoxType
        {
            /// <summary>
            /// A simple border.
            /// </summary>
            Basic,

            /// <summary>
            /// A strong border. Requires UTF-8.
            /// </summary>
            Strong,

            /// <summary>
            /// A border of double lines.
            /// </summary>
            Double,

            /// <summary>
            /// A border whose vertical lines are double.
            /// </summary>
            DoubleVertical,

            /// <summary>
            /// A border whose horizontal lines are double.
            /// </summary>
            DoubleHorizontal,

            /// <summary>
            /// A border adorned with dots rather than lines.
            /// </summary>
            Dotted,

            /// <summary>
            /// A border with rounded edges.
            /// </summary>
            Round
        }

        /// <summary>
        /// Describes the direction of something.
        /// </summary>
        public enum Direction
        {
            /// <summary>
            /// Direction is horizontal.
            /// </summary>
            Horizontal,

            /// <summary>
            /// Direction is vertical.
            /// </summary>
            Vertical
        }

        /// <summary>
        /// A set of foreground/text colours to be used with ColourManager.
        /// </summary>
        public enum ColourFG
        {
            /// <summary>
            /// Does not set a new colour.
            /// </summary>
            None,

            /// <summary>
            /// Resets the text colour to terminal standard.
            /// </summary>
            Reset,

            /// <summary>
            /// Sets the text colour to black.
            /// </summary>
            Black,

            /// <summary>
            /// Sets the text colour to bright black, or grey.
            /// </summary>
            BlackBright,

            /// <summary>
            /// Sets the text colour to blue.
            /// </summary>
            Blue,

            /// <summary>
            /// Sets the text colour to bright blue.
            /// </summary>
            BlueBright,

            /// <summary>
            /// Sets the text colour to cyan.
            /// </summary>
            Cyan,

            /// <summary>
            /// Sets the text colour to bright cyan.
            /// </summary>
            CyanBright,

            /// <summary>
            /// Sets the text colour to green.
            /// </summary>
            Green,

            /// <summary>
            /// Sets the text colour to bright green.
            /// </summary>
            GreenBright,

            /// <summary>
            /// Sets the text colour to magenta.
            /// </summary>
            Magenta,

            /// <summary>
            /// Sets the text colour to bright magenta.
            /// </summary>
            MagentaBright,

            /// <summary>
            /// Sets the text colour to red.
            /// </summary>
            Red,

            /// <summary>
            /// Sets the text colour to bright red.
            /// </summary>
            RedBright,

            /// <summary>
            /// Sets the text colour to white.
            /// </summary>
            White,

            /// <summary>
            /// Sets the text colour to bright white.
            /// </summary>
            WhiteBright,

            /// <summary>
            /// Sets the text colour to yellow.
            /// </summary>
            Yellow,

            /// <summary>
            /// Sets the text colour to bright yellow.
            /// </summary>
            YellowBright
        }

        /// <summary>
        /// A set of background colours to be used with ColourManager.
        /// </summary>
        public enum ColourBG
        {
            /// <summary>
            /// Does not set a new colour.
            /// </summary>
            None,

            /// <summary>
            /// Resets the background colour to terminal standard.
            /// </summary>
            Reset,

            /// <summary>
            /// Sets the background colour to black.
            /// </summary>
            Black,

            /// <summary>
            /// Sets the background colour to bright black, or grey.
            /// </summary>
            BlackBright,

            /// <summary>
            /// Sets the background colour to blue.
            /// </summary>
            Blue,

            /// <summary>
            /// Sets the background colour to bright blue.
            /// </summary>
            BlueBright,

            /// <summary>
            /// Sets the background colour to cyan.
            /// </summary>
            Cyan,

            /// <summary>
            /// Sets the background colour to bright cyan.
            /// </summary>
            CyanBright,

            /// <summary>
            /// Sets the background colour to green.
            /// </summary>
            Green,

            /// <summary>
            /// Sets the background colour to bright green.
            /// </summary>
            GreenBright,

            /// <summary>
            /// Sets the background colour to magenta.
            /// </summary>
            Magenta,

            /// <summary>
            /// Sets the background colour to bright magenta.
            /// </summary>
            MagentaBright,

            /// <summary>
            /// Sets the background colour to red.
            /// </summary>
            Red,

            /// <summary>
            /// Sets the background colour to bright red.
            /// </summary>
            RedBright,

            /// <summary>
            /// Sets the background colour to white.
            /// </summary>
            White,

            /// <summary>
            /// Sets the background colour to bright white.
            /// </summary>
            WhiteBright,

            /// <summary>
            /// Sets the background colour to yellow.
            /// </summary>
            Yellow,

            /// <summary>
            /// Sets the background colour to bright yellow.
            /// </summary>
            YellowBright,
        }
        
        /// <summary>
        /// Describes whether something is going or positioned Up or Down.
        /// </summary>
        public enum UpOrDown
        {
            /// <summary>
            /// Position or going Up.
            /// </summary>
            Up,

            /// <summary>
            /// Position or going Down.
            /// </summary>
            Down
        }

    }
}
