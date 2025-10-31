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
    }
}
