using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Step Inside: look up the preacher's verses in the Bible on Moon's phone.
    internal sealed class Chapter13 : Chapter
    {
        protected override int Id => 13;
        private Stage12Main S => Main.Cast<Stage12Main>();
        private int _level, _chapter, _verse = -1; private string _digits = ""; private float _typed; private int _wait;
        public override string Title => "Moon looks up verses on her phone.";
        public override string Help => "Find the verse the preacher names. Up and down: choose a book, then a chapter, then a verse. Enter: open it. Backspace: back.\nIn the chapters and verses, type a number to jump there.\ni: which verse he wants.";
        public override string Look() => "A man in a tie speaks at a wooden lectern. In front of him sit three people, seen from behind; Moon is the one on the right. Beside them is Moon's phone with the New Testament.";
        // Without paragraph signs, and without the spaces that the simplified Chinese text has between all its characters.
        private static string Verse(string t) => Tell.Plain(System.Text.RegularExpressions.Regex.Replace(t.Replace("\u00B6", ""), "(?<=[\u3000-\u9FFF\uFF00-\uFFEF]) +(?=[\u3000-\u9FFF\uFF00-\uFFEF])", ""));
        public override string Status() => "The preacher says: " + Tell.Stop(Tell.Plain(S.accounceText.text)) + " " + (_level == 0 ? "You're in the list of books." : _level == 1 ? "You're in the book " + Tell.Stop(S.currentBook.name.Trim()) : "You're in " + S.currentBook.name.TrimEnd('.') + ", chapter " + _chapter + ".");
        public override void Enter() { base.Enter(); _level = 0; _verse = -1; }
        private List<(string No, string Text)> Verses()
        {
            var l = new List<(string, string)>(); var t = S.scripturesContent.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                var c = t.GetChild(i); if (!c.gameObject.activeSelf) continue; var a = c.Find("Chapter"); var b = c.Find("Text"); if (a == null || b == null) continue;
                l.Add((Tell.Plain(Ui.TextOf(a.gameObject)), Verse(Ui.TextOf(b.gameObject))));
            }
            return l;
        }
        public override List<Item> Items()
        {
            var s = S; var l = new List<Item>();
            if (_level == 0)
            {
                foreach (var b in s.chaptersContent.GetComponentsInChildren<Stage12ChapterButton>(true)) { string n = b.chName; if (string.IsNullOrEmpty(n)) continue; l.Add(new Item(n, () => { s.GoToBook(n); _level = 1; Nav.Index = 0; _wait = 3; })); }
                return l;
            }
            if (_level == 1) { for (int i = 0; i < s.currentBook.scripture.Count; i++) { int c = i; l.Add(new Item("Chapter " + (c + 1), () => { s.GoToChapter(c); _chapter = c + 1; _level = 2; _verse = -1; Nav.Index = 0; _wait = 3; })); } return l; }
            foreach (var v in Verses()) { var x = v; l.Add(new Item(x.No + ". " + x.Text)); }
            return l;
        }
        public override void Tick()
        {
            var s = S; if (Shown(s.accounceBubble)) Watch(s.accounceText.gameObject, "The preacher: ");
            if (_wait > 0) _digits = "";
            if (_wait > 0 && --_wait == 0) { var l = Items(); if (l.Count > 0) Tell.Now((_level == 1 ? Tell.Stop(s.currentBook.name.Trim()) + " " : "") + Nav.Say(l)); }
            // The verse under the arrow keys is the one on the screen.
            if (_level == 2 && _wait == 0 && Nav.Index != _verse) { _verse = Nav.Index; int n = Verses().Count; s.scriptureScrollBar.value = n < 2 ? 0f : Mathf.Clamp01(1f - (_verse + 1f) / (n - 1f)); if (_verse == 0) s.scriptureScrollBar.value = 1f; }
        }
        public override void Back()
        {
            if (_level == 0) return;
            if (_level == 2) { _level = 1; Nav.Index = _chapter - 1; S.GoToBook(S.currentBook.name); } else { _level = 0; Nav.Index = 0; S.BackToCatalog(); }
            _wait = 3;
        }
        public override bool Keys()
        {
            if (_level == 0) return false;
            for (int d = 0; d < 10; d++)
                if (In.Letter(KeyCode.Alpha0 + d) || In.Letter(KeyCode.Keypad0 + d))
                {
                    if (Time.unscaledTime - _typed > 1.5f) _digits = ""; _typed = Time.unscaledTime; _digits += d;
                    var l = Items(); if (int.TryParse(_digits, out int n) && n >= 1 && n <= l.Count) { Nav.Index = n - 1; Tell.Now(Nav.Say(l)); } else Tell.Now("There's no " + _digits + " here.");
                    return true;
                }
            return false;
        }
    }
}
