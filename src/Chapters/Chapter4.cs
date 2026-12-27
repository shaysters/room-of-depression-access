using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Over Weight: the lift is too full, so things have to come out of the bag. Each one brings back a memory.
    internal sealed class Chapter4 : Chapter
    {
        protected override int Id => 4;
        private Stage4Main S => Main.Cast<Stage4Main>();
        private bool _next; private int _weight, _memory;
        public override string Title => "Moon's bag. The lift shows " + S.showingWeight + " kilograms, and only 300 are allowed. Take things out.";
        public override string Help => "Up and down: choose a thing in the bag. Enter: take it out.\nWhen a memory has ended, Enter goes on.\ni: hear the weight.";
        public override string Look() => S.pickingFlashBack != null ? Pictures.Of("memory" + _memory) : "Moon's open bag, seen from above, with her things inside. On the wall the lift's red display shows " + S.showingWeight + " kilograms.";
        public override string Status() => "The lift shows " + S.showingWeight + " kilograms. 300 are allowed.";
        public override void Enter() { base.Enter(); _next = false; _weight = S.weight; }
        public override List<Item> Items()
        {
            var l = new List<Item>(); var s = S;
            if (s.pickingFlashBack != null) return l;
            foreach (var o in s.itemList)
            {
                if (!o.activeInHierarchy) continue; var g = o; var im = g.GetComponent<UnityEngine.UI.Image>();
                string n = Pictures.Of(im != null && im.sprite != null ? im.sprite.name : ""); if (n.Length == 0) n = g.name;
                l.Add(new Item(n, () => Take(g, n)));
            }
            return l;
        }
        private void Take(GameObject g, string name)
        {
            if (!M.isControllable || S.pickingFlashBack != null) return;
            Drag.Begin(g); g.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -460f);
            _memory = g.GetComponent<Stage4DragDrop>().itemId + 1; // the game counts from 0
            Tell.Now("You take out " + name + ".");
            string p = Pictures.Of("memory" + _memory); if (p.Length > 0 && Settings.Describe.On) Tell.Queue(p);
        }
        public override void Tick()
        {
            var s = S; if (s.score >= 5 && s.depressionText.fade > 0f) Watch(s.depressionText.gameObject);
            if (s.isNextAvailable && !_next) { Sounds.Play(Sounds.High, 0f, 1f, 0.5f); if (Settings.Hints.On) Tell.Queue("Press Enter to go on."); }
            _next = s.isNextAvailable;
            if (s.showingWeight == s.weight && s.weight != _weight) { _weight = s.weight; Tell.Queue("The lift shows " + _weight + " kilograms."); }
        }
        public override bool Keys()
        {
            var s = S; if (s.pickingFlashBack == null) return false;
            if (!In.Go) return !In.Letter(KeyCode.V) && !In.Letter(KeyCode.I);
            if (!s.isNextAvailable) return true;
            // The same steps as the game's Next arrow.
            GameClick.Press(); return true;
        }
    }
}
