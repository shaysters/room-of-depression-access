using System.Collections.Generic;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The mod's keyboard. Tests add pretend keys here.
    internal static class In
    {
        internal static readonly HashSet<KeyCode> Fake = new HashSet<KeyCode>();
        private static readonly HashSet<KeyCode> FakeBefore = new HashSet<KeyCode>();
        private static readonly HashSet<KeyCode> FakeNow = new HashSet<KeyCode>();

        internal static void Frame()
        {
            FakeBefore.Clear(); foreach (var k in FakeNow) FakeBefore.Add(k);
            FakeNow.Clear(); foreach (var k in Fake) FakeNow.Add(k);
        }

        public static bool Down(KeyCode k) => (FakeNow.Contains(k) && !FakeBefore.Contains(k)) || Input.GetKeyDown(k);
        public static bool Held(KeyCode k) => FakeNow.Contains(k) || Input.GetKey(k);
        public static bool Shift => Held(KeyCode.LeftShift) || Held(KeyCode.RightShift);
        public static bool Ctrl => Held(KeyCode.LeftControl) || Held(KeyCode.RightControl);
        public static bool Alt => Held(KeyCode.LeftAlt) || Held(KeyCode.RightAlt);
        public static bool Enter => !Alt && (Down(KeyCode.Return) || Down(KeyCode.KeypadEnter));
        // Space stays the game's own key during the story and the games; in menus it works like Enter.
        public static bool Go => Enter || Nav.InMenu && Down(KeyCode.Space);
        public static bool GoHeld => Held(KeyCode.Return) || Held(KeyCode.KeypadEnter);
        // A letter command: only without Ctrl or Alt, so screen reader and Windows shortcuts pass by.
        public static bool Letter(KeyCode k) => !Ctrl && !Alt && !Held(KeyCode.LeftWindows) && !Held(KeyCode.RightWindows) && Down(k);
        public static int X => (Held(KeyCode.RightArrow) ? 1 : 0) - (Held(KeyCode.LeftArrow) ? 1 : 0);
        public static int Y => (Held(KeyCode.UpArrow) ? 1 : 0) - (Held(KeyCode.DownArrow) ? 1 : 0);
    }
}
