using System;
using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    internal sealed class Item
    {
        public Func<string> Label; public Action Act; public Action<int> Adjust;
        public Item(Func<string> label, Action act = null, Action<int> adjust = null) { Label = label; Act = act; Adjust = adjust; }
        public Item(string label, Action act = null, Action<int> adjust = null) : this(() => label, act, adjust) { }
    }

    // One place in the game: a menu, or one chapter's game.
    internal abstract class Place
    {
        public abstract bool Active();
        public virtual string Title => "";
        public virtual string Help => "";
        public virtual void Enter() { }
        public virtual void Leave() { }
        public virtual void Tick() { }
        // Keys the place handles itself. True: nobody else sees them this frame.
        public virtual bool Keys() => false;
        public virtual List<Item> Items() => null;
        public virtual bool SayFirst => true;
        public virtual string Status() => "";
        public virtual string Look() => "";
        public virtual void Back() { }
        // Something is in the player's hand, and Escape puts it back.
        public virtual bool Holding => false;
        // Said when a list closes and the thing is still in the hand.
        public virtual string InHand => "You're still holding it. " + Status();
    }

    // Finds where the player is and moves through its list with the arrow keys.
    internal static class Nav
    {
        internal static readonly List<Place> Places = new List<Place>
        {
            new HelpList(), new SoundList(), new ModSettings(), new SettingsScreen(), new PauseMenu(), new Gallery(), new StartMenu(), new ChapterSelect(),
            new Credits(), new CreditLinks(), new Corridor(), new Chapter1(), new Chapter2(), new Chapter3(), new Chapter4(), new Chapter5(), new Chapter6(), new Chapter7(), new Chapter8(), new Chapter9(), new Chapter10(), new Chapter11(), new Chapter12(), new Chapter13(), new Chapter14(), new Chapter15(), new Chapter16(), new Chapter17(), new Chapter18(), new Chapter19(), new Chapter20(),
        };
        internal static Place Now; internal static int Index;
        internal static bool InMenu => Now != null && !(Now is Chapter);
        private static int _backAt = -1; private static Place _backOf;
        private static int _menuIndex; private static Place _under; private static int _underIndex; private static Place _helpOf; private static int _helpIndex;
        internal static void Restart() { Now = null; _menuIndex = 0; }

        // Escape also opens the game's settings. While the mod needs the key itself, the game's own switch for that is off.
        private static MainGameView _blocked; private static int _blockTill;
        private static void OwnEscape()
        {
            bool own = Now != null && Now.Holding; var m = MainGameView.Instance;
            if (own) _blockTill = Time.frameCount + 3;
            if (Time.frameCount <= _blockTill && m != null && m.allowGoToSettings) { m.allowGoToSettings = false; _blocked = m; }
            if (_blocked != null && Time.frameCount > _blockTill) { _blocked.allowGoToSettings = true; _blocked = null; }
        }

        private static bool Overlay(Place p) => p is ModSettings || p is SoundList || p is HelpList || p is SettingsScreen;
        internal static void Tick() { NewChapter(); Freeze.Tick(ModSettings.Open || HelpList.IsOpen); Step(); OwnEscape(); }
        // Going on from a tunnel, the game leaves the player's control on until the next chapter's game begins. A chapter that
        // is opened from the menu starts without it, and that is what tells the mod when the story is over. So: off here, too.
        private static MainGameView _view; private static int _stage;
        private static void NewChapter()
        {
            var m = MainGameView.Instance; if (m == null) { _view = null; return; }
            if (_view != null && _view.Pointer == m.Pointer && _stage != m.stageId) m.isControllable = false;
            if (_view == null || _stage != m.stageId) Story.Scene = "";
            _view = m; _stage = m.stageId;
        }
        private static void Step()
        {
            Place p = null;
            foreach (var x in Places) if (x.Active()) { p = x; break; }
            if (p != Now)
            {
                _backOf = null; // the game has gone back by itself, or it is another place now
                bool over = Overlay(p), was = Overlay(Now);
                if (over && Now != null && !was || over && Now == null) { _under = Now; _underIndex = Index; }
                if (p is HelpList) { _helpOf = was ? Now : null; _helpIndex = Index; } // help inside a list: back to the same line
                bool line = Now is HelpList && p != null && p == _helpOf;
                if (Now != null) Host.Run("Leave", Now.Leave); // also under a list: nothing may go on moving by itself
                bool back = was && !over && p == _under;
                if (Now is StartMenu) _menuIndex = Index; else if (Now is Chapter) _menuIndex = 0;
                bool _wasGame = Now is SettingsScreen; Now = p; Index = back ? _underIndex : p is StartMenu ? _menuIndex : 0;
                if (back) { if (p is Chapter) Host.Run("Tick", p.Tick); /* what changed meanwhile, before saying where the player is */ var l = p?.Items(); if (p != null && p.Holding) Tell.Queue(p.InHand); else if (l != null && l.Count > 0) Tell.Queue(Say(l)); else if (_wasGame) Tell.Queue("Settings closed."); }
                else if (p != null)
                {
                    p.Enter(); if (line) Index = _helpIndex;
                    var l = p.SayFirst ? p.Items() : null;
                    string s = Tell.Stop(p.Title);
                    if (l != null && l.Count > 0) s += " " + Say(l);
                    if (s.Length > 0) Tell.Queue(s);
                }
            }
            if (In.Letter(KeyCode.H) && !(p is HelpList) && !Typing) { HelpList.Open(p); return; }
            if (In.Letter(KeyCode.M) && !Typing) { if (HelpList.IsOpen) { HelpList.Shut(); if (!ModSettings.Open) ModSettings.Toggle(); } else ModSettings.Toggle(); return; }
            if (In.Letter(KeyCode.R) && !Typing) { Story.Repeat(); return; }
            if (p != null) Host.Run(p.GetType().Name + " tick", p.Tick);
            bool overlay = Overlay(p);
            if (!overlay && In.Go && Story.Advance(In.Enter)) return;
            if (In.Ctrl && In.Down(KeyCode.K) && p is Chapter ch)
            {
                if (Settings.Skip.On) ch.Skip(); else Tell.Now("Skipping is off. Turn it on in the mod settings, m.");
                return;
            }
            if (p == null) { if (In.Letter(KeyCode.V)) SayLook(); return; }
            if (p.Keys()) return;
            if (In.Letter(KeyCode.V)) { SayLook(); return; }
            if (In.Letter(KeyCode.I)) { string st = p.Status(); Tell.Now(st.Length > 0 ? st : "Nothing to report here."); return; }
            // Escape and Backspace are the game's own keys too: go back only if the game hasn't done it by itself.
            if (_backOf != null && Time.frameCount >= _backAt) { var b = _backOf; _backOf = null; if (b == p) { p.Back(); return; } }
            if (In.Down(KeyCode.Escape) || In.Down(KeyCode.Backspace)) { if (Overlay(p) && !(p is SettingsScreen)) p.Back(); else { _backOf = p; _backAt = Time.frameCount + 3; } return; }
            int by = In.Down(KeyCode.DownArrow) ? 1 : In.Down(KeyCode.UpArrow) ? -1 : 0;
            int side = In.Down(KeyCode.RightArrow) ? 1 : In.Down(KeyCode.LeftArrow) ? -1 : 0;
            if (by == 0 && side == 0 && !In.Go) return;
            var items = p.Items();
            if (items == null || items.Count == 0) return;
            Index = Mathf.Clamp(Index, 0, items.Count - 1);
            var it = items[Index];
            if (side != 0 && it.Adjust != null) { it.Adjust(side); Tell.Now(it.Label()); return; }
            if (by == 0) by = side;
            if (by != 0) { Index = (Index + by + items.Count) % items.Count; Tell.Now(Say(items)); return; }
            if (it.Act != null) it.Act();
            else if (it.Adjust != null) { it.Adjust(1); Tell.Now(it.Label()); }
        }

        internal static bool Typing = false;
        internal static string Say(List<Item> l) { if (l == null || l.Count == 0) return ""; Index = Mathf.Clamp(Index, 0, l.Count - 1); string s = l[Index].Label().Trim().TrimEnd(','); return s + (l.Count > 1 ? (s == Tell.Stop(s) ? " " : ", ") + (Index + 1) + " of " + l.Count : ""); }
        private static void SayLook()
        {
            string s = Now != null ? Now.Look() : "";
            if (s.Length == 0) s = Story.Scene;
            Tell.Now(s.Length > 0 ? s : "Nothing to describe here.");
        }
    }

    internal sealed class ModSettings : Place
    {
        private static bool _open; internal static bool Open => _open;
        internal static bool AtSounds;
        public static void Toggle() { SoundList.Shut(); _open = !_open; if (!_open) Tell.Now("Mod settings closed."); }
        public override bool Active() => _open;
        public override string Title => "Mod settings";
        public override string Help => "Up and down: choose. Left and right: change. Enter on Sound glossary: hear the mod's sounds. m: close.";
        public override List<Item> Items()
        {
            var l = new List<Item>();
            foreach (var o in Settings.All) { var c = o; l.Add(new Item(() => c.Label + ". " + c.About, null, c.Step)); }
            l.Add(new Item("Sound glossary. Hear each of the mod's sounds and what it means.", SoundList.Open));
            l.Add(new Item("Close", Toggle));
            return l;
        }
        // Back from the glossary: on its line again.
        public override void Enter() { if (AtSounds) Nav.Index = Settings.All.Count; AtSounds = false; }
        public override void Back() { Toggle(); }
    }

    internal sealed class HelpList : Place
    {
        private static bool _open; private static List<Item> _l; internal static bool IsOpen => _open; internal static void Shut() { _open = false; }
        public static void Open(Place p)
        {
            _l = new List<Item>();
            if (p != null && p.Help.Length > 0) foreach (string s in p.Help.Split('\n')) _l.Add(new Item(s));
            foreach (string s in new[] {
                "Arrow keys: move through the list. Enter: choose, or go on in the story.",
                "r: repeat the last story line.", "v: describe the picture.", "i: how the current game is going.",
                "m: mod settings and the sound glossary.", "Escape: the game's settings, or back.", "h: this help. Enter or Escape closes it." }) _l.Add(new Item(s));
            foreach (var i in _l) i.Act = Close;
            _open = true;
        }
        private static void Close() { _open = false; Tell.Now("Help closed."); }
        public override bool Active() => _open;
        public override string Title => "Help";
        public override List<Item> Items() => _l;
        public override void Back() { Close(); }
        public override bool Keys() { if (In.Letter(KeyCode.H)) { Close(); return true; } return false; }
    }
}
