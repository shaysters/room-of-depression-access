using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    [BepInPlugin(Id, Title, Version)]
    public class Plugin : BasePlugin
    {
        public const string Id = "shaysters.roomofdepression.access";
        public const string Title = "Room of Depression Access";
        public const string Version = "0.9.0";

        internal static new ManualLogSource Log;
        internal static string Folder;

        public override void Load()
        {
            Log = base.Log;
            Folder = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            if (!Tell.Muted) PrismOutput.Start(Folder);
            Settings.Load();
            var h = new Harmony(Id);
            foreach (Type t in typeof(Plugin).Assembly.GetTypes())
            {
                if (!Attribute.IsDefined(t, typeof(HarmonyPatch))) continue;
                try { h.CreateClassProcessor(t).Patch(); }
                catch (Exception e) { Log.LogWarning("Skipped the hooks in " + t.Name + ": " + (e.InnerException ?? e).Message); }
            }
            AddComponent<Host>();
            Log.LogInfo(Title + " " + Version + " loaded, Unity " + Application.unityVersion + ".");
            Tell.Queue(Title + " " + Version + " loaded. Press h for help.");
        }
    }

    // The one object the mod puts in the game. Everything else is plain code called from here,
    // each part guarded so that a problem in one can't silence the others.
    public class Host : MonoBehaviour
    {
        public Host(IntPtr p) : base(p) { }

        private void Update()
        {
            In.Frame();
            Run("Sounds", Sounds.Tick);
            Run("Story", Story.Tick);
            Run("Nav", Nav.Tick);
        }

        private static string _lastError;
        internal static void Run(string name, Action a)
        {
            try { a(); }
            catch (Exception e)
            {
                string s = name + ": " + e;
                if (s != _lastError) Plugin.Log.LogError(_lastError = s);
            }
        }
    }
}
