using System.Collections.Generic;

namespace RoomOfDepressionAccess
{
    // What the game's drawings show, by the drawing's own name.
    internal static partial class Pictures
    {
        private static readonly Dictionary<string, string> D = new Dictionary<string, string>();
        public static string Of(string sprite) => sprite != null && D.TryGetValue(sprite, out var s) ? s : "";
    }
}
