using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;
using UnityEngine.UI;

namespace RoomOfDepressionAccess
{
    // The rolling credits after the last chapter. The game shows each page only for a few seconds, so all of it is a list, too.
    internal sealed class Credits : Place
    {
        private static CreditCanvas C { get { var m = MainGameView.Instance; return m != null ? m.creditCanvas : null; } }
        private string _text = "", _pic = ""; private readonly string[] _shown = new string[2];
        public override bool Active() { var c = C; return c != null && c.gameObject.activeInHierarchy; }
        public override string Title => "Credits. Up and down arrow read them at your own pace.";
        public override bool SayFirst => false;
        public override string Help => "Up and down: read the credits at your own pace.\nEscape: skip them, if the game allows it already.";
        internal static List<Item> Lines()
        {
            var l = new List<Item>(); string last = "", names = "";
            for (int i = 1; i < 60; i++)
            {
                string s = Database.GetLocalizedText("creditLine" + i) ?? ""; if (s.Length == 0 || s.Contains("creditLine")) break;
                string t = Ui.Loc("creditTitle" + i, ""); if (t.Contains("creditTitle")) t = "";
                s = Tell.Plain(s.Replace("\\n", "\n").Trim('\n').Replace("\n\n", "\n").Replace("\n", ", "));
                if (names.Length > 0 && t != last) { string x = last + ": " + names; l.Add(new Item(x)); names = ""; }
                names += (names.Length > 0 ? ", " : "") + s; last = t;
            }
            if (names.Length > 0) l.Add(new Item(last.Length > 0 ? last + ": " + names : names));
            return l;
        }
        public override List<Item> Items() => Lines();
        public override string Look() => _pic.Length > 0 ? _pic : "The credits roll on a white page.";
        public override void Enter() { _text = _pic = ""; _shown[0] = _shown[1] = null; }
        public override void Tick()
        {
            var c = C; string t = c.scriptText != null ? Tell.Plain(c.scriptText.text.Replace("</size>", ". ").Replace("\\n", ", ").Replace("\n", ", ")) : "";
            if (t != _text) { _text = t; if (t.Length > 0) Plugin.Log.LogInfo("CREDITS: " + t); }
            // Two image slots take turns; a new picture fades in on one of them while the other fades out.
            Image[] both = { c.display1, c.display2 };
            for (int i = 0; i < 2; i++)
            {
                var im = both[i]; if (im == null || im.sprite == null || im.color.a < 0.4f || im.sprite.name == _shown[i]) continue;
                _shown[i] = im.sprite.name; string p = Pictures.Of(_shown[i]); if (p.Length == 0) continue; _pic = p; if (Settings.Describe.On) Tell.Queue(p);
            }
        }
    }

    // The last screen: links to the makers' pages, and the way back to the main menu.
    internal sealed class CreditLinks : Place
    {
        private static CreditView _v; private int _page = -1; private static float _next;
        public override bool Active()
        {
            if (_v == null) { if (Time.unscaledTime < _next) return false; _next = Time.unscaledTime + 0.5f; _v = Object.FindObjectOfType<CreditView>(); }
            return _v != null && _v.gameObject.activeInHierarchy;
        }
        private int Page => _v.page2 != null && _v.page2.activeInHierarchy ? 2 : 1;
        public override string Title => "";
        public override bool SayFirst => false;
        public override string Help => "Up and down: go through the page. Enter: choose.\nEscape: back to the main menu.";
        public override void Enter() { _page = -1; }
        public override void Tick()
        {
            if (Page == _page) return; _page = Page; Nav.Index = 0; Tell.Queue((Database.isDemo && _page == 1 ? "" : "Credits, page " + _page + ". ") + Nav.Say(Items()));
        }
        public override string Look() => (Page == 1) != Database.isDemo ? "A small painting: wide red waves like a red sea, with little black figures scattered all over them, and a row of grey and white bars along the top edge." : "Only text on a white page.";
        public override List<Item> Items()
        {
            var v = _v; var l = new List<Item>(); var root = Page == 2 ? v.page2 : v.page1;
            var texts = Texts(root);
            if (Database.isDemo && Page == 1) l.Add(new Item(string.Join(" ", texts))); // the end of the demo, a few short lines
            else foreach (string s in texts) l.Add(new Item(s));
            foreach (var i in Credits.Lines()) l.Add(i);
            l.Add(new Item("Facebook page of the makers, opens your browser", () => v.GoToFacebook()));
            l.Add(new Item("Instagram page of the makers, opens your browser", () => v.GoToIns()));
            l.Add(new Item("Twitter page of the makers, opens your browser", () => v.GoToTwitter()));
            if (Page == 1 && v.page2 != null) l.Add(new Item("Next page", () => v.NextPage())); else if (Page == 2) l.Add(new Item("Previous page", () => v.PrevPage()));
            l.Add(new Item("Back to the main menu", () => v.BackToMenu()));
            return l;
        }
        private static List<string> Texts(GameObject g)
        {
            // from top to bottom, as on the page
            var found = new List<(float Y, string S)>();
            foreach (var t in g.GetComponentsInChildren<Text>()) if (t.GetComponentInParent<Button>() == null) found.Add((t.transform.position.y, Tell.Plain(t.text)));
            foreach (var t in g.GetComponentsInChildren<SuperTextMesh>()) if (t.GetComponentInParent<Button>() == null) found.Add((t.transform.position.y, Tell.Plain(t.text)));
            found.Sort((x, y) => y.Y.CompareTo(x.Y));
            var l = new List<string>();
            foreach (var f in found) if (f.S.Length > 1 && f.S != "RoomOfDepression" && !l.Contains(f.S)) l.Add(f.S); // that one is a name inside the game
            return l;
        }
        public override void Back() { _v.BackToMenu(); }
    }
}
