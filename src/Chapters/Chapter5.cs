using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Eat: find the four favourite ingredients in the right order, then eat the burger.
    internal sealed class Chapter5 : Chapter
    {
        protected override int Id => 5;
        private Stage5Main S => Main.Cast<Stage5Main>();
        private static readonly string[] Names = { "fried egg", "lettuce", "tomato", "cheese", "bacon", "pickles", "beef patty", "mushrooms", "potato patty", "ham", "onion rings", "pineapple" };
        private static readonly string[] Place4 = { "Top", "Second", "Third", "Bottom" };
        private string _last = ""; private int _count; private bool _checked, _part2; private float _fed;
        public override string Title => S.part2.activeInHierarchy ? "" : "Build a burger: choose four ingredients, from top to bottom.";
        public override string Help => S.part2.activeInHierarchy ? "Enter: take a bite of the burger." : "Up and down: choose an ingredient. Enter: put it on the burger.\nAfter four, you hear how good each one was: right place, right but in the wrong place, or not wanted.\ni: what's on the burger, and how the last one went.";
        public override string Look() => S.part2.activeInHierarchy ? "Moon looks straight at you and chews with an empty face. In front of her the burger lies on a tray. A green bar shows how full she is; there's a mark at half." + (S.satiety > 0.05f ? " The blue behind her is getting darker, and black ink drips from the top edge. She looks sad now." : "") : "An empty burger bun with four dashed lines between its halves. Beside it a menu board with twelve ingredients. Above the bun a note says: a yellow triangle means a favourite in the wrong order, a green circle a favourite in the right order.";
        public override string Status()
        {
            var s = S; if (s.part2.activeInHierarchy) return "Moon is " + Mathf.RoundToInt(Mathf.Clamp01(s.satiety) * 100f) + " percent full.";
            var l = new List<string>(); for (int i = 0; i < s.selectingItemsId.Count; i++) l.Add(Names[s.selectingItemsId[i]]);
            return (l.Count == 0 ? "The burger is empty. " : "On the burger: " + string.Join(", ", l) + ". ") + (_last.Length > 0 ? "Last try: " + _last : "");
        }
        public override void Enter() { base.Enter(); _last = ""; _count = 0; _checked = false; _part2 = false; }
        public override List<Item> Items()
        {
            var l = new List<Item>(); var s = S;
            if (s.part2.activeInHierarchy) { l.Add(new Item("Take a bite", Bite)); return l; }
            for (int i = 0; i < Names.Length; i++) { int id = i; l.Add(new Item(() => Names[id] + (S.selectingItemsId.Contains(id) ? ", on the burger" : ""), () => Put(id))); }
            return l;
        }
        private void Put(int id)
        {
            var s = S;
            if (!M.isControllable || s.selectingItemsId.Count >= 4) { Tell.Now("One moment."); return; }
            if (s.selectingItemsId.Contains(id)) { Tell.Now("Already on the burger."); return; }
            int n = s.selectingItemsId.Count; s.ClickItem(id); Tell.Now(Place4[n] + ": " + Names[id] + ".");
        }
        private void Bite()
        {
            var s = S; if (!s.hamburgerClickable || M.topDialogCanvas.IsTopDialogging()) { Tell.Now("One moment."); return; }
            Drag.Click(s.part2Hamburger); if (s.hamburgerClickable) s.ClickHamburger();
        }
        public override void Tick()
        {
            var s = S;
            if (s.part2.activeInHierarchy)
            {
                if (!_part2) { _part2 = true; _fed = s.satiety; Nav.Index = 0; Tell.Queue("The burger is ready. Press Enter to take a bite."); }
                else if (s.hamburgerClickable && s.satiety > _fed + 0.001f) { _fed = s.satiety; Tell.Queue(Mathf.RoundToInt(_fed * 100f) + " percent full."); }
                return;
            }
            int n = s.selectingItemsId.Count;
            if (n == 4) for (int i = 0; i < 4; i++) _ids[i] = s.selectingItemsId[i];
            if (n == 4 && !_checked && Marks()) { _checked = true; _last = Result(s.selectingItems); Tell.Queue(_last); }
            // The result came and went under the game's settings: it still stands in the row for the last try.
            if (n == 0 && _count == 4 && !_checked) { _last = Result(s.prevSelectingItems); Tell.Queue(_last); }
            if (n == 0 && _count == 4) _checked = false;
            _count = n;
        }
        // The result shows one ingredient after the other; it's complete when the last one has its colour.
        private bool Marks() { var bg = S.selectingItems[3].GetComponent<UnityEngine.UI.Image>().sprite; return bg != null && bg.name != S.whiteBg.name; }
        private readonly int[] _ids = new int[4];
        private string Result(Il2CppSystem.Collections.Generic.List<GameObject> row)
        {
            var s = S; var l = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                var m = row[i].transform.Find("Mark").GetComponent<UnityEngine.UI.Image>().sprite;
                string r = m != null && m.name == s.circle.name ? "right place" : m != null && m.name == s.triangle.name ? "right, but wrong place" : "not wanted";
                l.Add(Names[_ids[i]] + ": " + r);
            }
            return string.Join(". ", l) + ".";
        }
    }
}
