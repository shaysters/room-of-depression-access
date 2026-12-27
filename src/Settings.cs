using System;
using System.Collections.Generic;
using System.IO;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The mod's own settings, kept in a small file of its own and changed only in the game.
    internal sealed class Option
    {
        public readonly string Key, Name, About; public readonly string[] Values; public int Index; private readonly int _default;
        public Option(string key, string name, int def, string about, params string[] values) { Key = key; Name = name; Index = _default = def; About = about; Values = values; Settings.All.Add(this); }
        public bool On => Index == 1;
        public void Load() { Index = Mathf.Clamp(Settings.Saved.TryGetValue(Key, out int v) ? v : _default, 0, Values.Length - 1); }
        public void Step(int by) { Index = (Index + by + Values.Length) % Values.Length; Settings.Save(); }
        public string Label => Name + ": " + Values[Index];
    }

    internal static class Settings
    {
        internal static readonly List<Option> All = new List<Option>();
        internal static readonly Dictionary<string, int> Saved = new Dictionary<string, int>();
        private static readonly string[] OffOn = { "off", "on" };
        public static readonly Option ReadVoiced = new Option("voiced", "Read lines that are already voiced", 0, "Your screen reader also speaks the lines the actor says.", OffOn);
        public static readonly Option Describe = new Option("describe", "Picture descriptions", 1, "Describes new scenes by themselves. The v key always works.", OffOn);
        public static readonly Option Hints = new Option("hints", "Hints", 0, "Says when you can press Enter to go on, not only with a tone.", OffOn);
        public static readonly Option Time = new Option("time", "Timed games", 0, "Slower gives more time where the game has a time limit.", "normal", "slower", "much slower");
        public static readonly Option Volume = new Option("volume", "Mod sounds", 1, "How loud the mod's guide sounds are.", "quiet", "normal", "loud");
        public static readonly Option Skip = new Option("skip", "Allow skipping a chapter's game", 0, "When on, Control plus k finishes the current game, or takes you past the tunnels.", OffOn);
        private static string FileName => Path.Combine(BepInEx.Paths.ConfigPath, "RoomOfDepressionAccess-settings.txt");
        public static void Load()
        {
            try { if (File.Exists(FileName)) foreach (string l in File.ReadAllLines(FileName)) { int i = l.IndexOf('='); if (i > 0 && int.TryParse(l.Substring(i + 1), out int v)) Saved[l.Substring(0, i)] = v; } }
            catch (Exception e) { Plugin.Log.LogWarning("Settings not read: " + e.Message); }
            foreach (var o in All) o.Load();
        }
        public static void Save()
        {
            try { var l = new List<string>(); foreach (var o in All) l.Add(o.Key + "=" + o.Index); File.WriteAllLines(FileName, l); }
            catch (Exception e) { Plugin.Log.LogWarning("Settings not saved: " + e.Message); }
        }
        public static float Ease => 1f / Slow;
        public static float Slow => Time.Index == 0 ? 1f : Time.Index == 1 ? 0.6f : 0.35f;
    }
}
