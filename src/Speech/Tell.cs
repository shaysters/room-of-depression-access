using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace RoomOfDepressionAccess.Speech
{
    // The one way the mod speaks. Every line is also logged as SAY (or SAY! when it interrupts).
    internal static class Tell
    {
        public static bool Muted;
        public static readonly List<string> Recent = new List<string>();
        private static string _last = ""; private static float _at = -10f;

        public static void Now(string text) { Out(text, true); }
        public static void Queue(string text) { Out(text, false); }

        private static void Out(string text, bool interrupt)
        {
            text = Plain(text);
            if (text.Length == 0) return;
            if (!interrupt && text == _last && Time.unscaledTime - _at < 1.5f) return;
            _last = text; _at = Time.unscaledTime;
            Recent.Add(text); if (Recent.Count > 200) Recent.RemoveAt(0);
            Plugin.Log.LogInfo((interrupt ? "SAY!: " : "SAY: ") + text);
            if (!Muted) PrismOutput.Send(text, interrupt);
        }

        // <b>, <color=..> and Super Text Mesh's <j>, <w=..>, <d=..> and so on.
        private static readonly Regex Tags = new Regex(@"</?[a-zA-Z][a-zA-Z0-9]*(=[^<>]*)?\s*/?>");
        private static readonly Regex Space = new Regex(@"\s+");
        public static string Plain(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            return Space.Replace(Tags.Replace(t.Replace("\\n", " "), " "), " ").Trim();
        }
        public static string Count(int n, string one) => n + " " + one + (n == 1 ? "" : "s");
        public static string Stop(string t) => t.Length == 0 || ".!?:;)…。！？".IndexOf(t[t.Length - 1]) >= 0 ? t : t + ".";
    }
}
