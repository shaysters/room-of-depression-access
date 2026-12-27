using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Work again, and this time the button helps. Then a burger, and the leftovers go home in a box.
    internal sealed class Chapter18 : NumberPad
    {
        protected override int Id => 18;
        private Stage17Main S => Main.Cast<Stage17Main>();
        protected override (int, string, int) Now3() { var s = S; var t = s.taskTextList[s.currentTaskId % 3].GetComponentInChildren<Stage17Task>(); return t == null ? (0, "", 0) : (s.currentTaskId, t.taskContent, t.taskStringIndex); }
        protected override Transform Thoughts => S.bubbleParent.transform;
        protected override GameObject Calm => S.buttonConcentrate;
        protected override GameObject PadRoot => S.numberPad;
        protected override bool CalmBusy => S.isDuringConcentrateButtonAnimation;
        protected override void PressCalm() { S.ConcentrateButtonClick(); }
        protected override string CalmName => "Calm";
        private bool Eating => S.part2.activeInHierarchy;
        private bool _eat; private float _fed; private int _step = -1; private readonly Carry _carry = new Carry();
        // Both the burger and the lid belong in the box on the right.
        private static readonly Vector2 Box = new Vector2(1240f, -253f);
        public override string Title => Eating ? "" : base.Title;
        public override bool Holding => _carry.On;
        public override string Help => !Eating ? base.Help : !S.isPart2B ? "Enter: take a bite of the burger." : _carry.On ? "Arrow keys: carry it to the box. The clicks come from the side the box is on. Over the box it stops by itself. Enter: put it down. Backspace: put it back." : "Enter: do the next step of packing up the leftovers.";
        public override string Look() => !Eating ? base.Look() : S.isPart2B ? (S.part2BStep <= 1 ? "A tray with a half-eaten burger on open paper. " : S.part2BStep == 2 ? "The burger, wrapped in its paper, lies on the tray. " : "The tray is empty; the wrapped burger lies in the box. ") + "To the right are the two halves of a cream-coloured take-away box: the bottom half, and above it the lid." : "Moon looks straight at you and chews with a calm face, in front of a light blue background. Beside her a burger lies on open paper on a tray. A bar shows how full she is; there's a mark at half.";
        public override string Status() => !Eating ? base.Status() : S.isPart2B ? Next() : "Moon is " + Mathf.RoundToInt(Mathf.Clamp01(S.satiety) * 100f) + " percent full.";
        private string Next() { int p = S.part2BStep; return p == 1 ? "Wrap the rest of the burger in paper: press Enter." : p == 2 ? "The wrapped burger belongs in the box. Press Enter to pick it up." : p == 3 ? "Now the lid of the box. Press Enter to pick it up." : "The leftovers are packed."; }
        public override void Enter() { base.Enter(); _eat = false; _step = -1; _carry.Drop(); }
        public override void Tick()
        {
            var s = S; if (!Eating) { base.Tick(); return; }
            if (!_eat) { _eat = true; _fed = s.satiety; Tell.Queue("A burger lies in front of Moon. Press Enter to take a bite."); return; }
            if (!s.isPart2B) { if (s.hamburgerClickable && s.satiety > _fed + 0.001f) { _fed = s.satiety; Tell.Queue(Mathf.RoundToInt(_fed * 100f) + " percent full."); } return; }
            if (s.part2BStep != _step && s.part2BStep >= 1) { _step = s.part2BStep; _carry.Drop(); Tell.Queue(Next()); }
        }
        private Stage17DragDrop Piece() { foreach (var d in S.GetComponentsInChildren<Stage17DragDrop>()) if (d.stepId == S.part2BStep && !d.isEnd) return d; return null; }
        public override bool Keys()
        {
            if (!Eating) return base.Keys(); var s = S;
            if (_carry.On)
            {
                if (In.Down(KeyCode.Backspace) || In.Down(KeyCode.Escape)) { _carry.PutBack(); Tell.Now("Put back."); return true; }
                if (!In.Go) return _carry.Move();
                var d = _carry.Thing.GetComponent<Stage17DragDrop>(); _carry.Release();
                if (d.isEnd) { Sounds.Play(Sounds.Good, 0f, 1f, 0.6f); } else Tell.Now("That's beside the box. It goes back.");
                return true;
            }
            if (!In.Go) return false;
            if (!s.isPart2B)
            {
                if (!s.hamburgerClickable || M.topDialogCanvas.IsTopDialogging()) { Tell.Now("One moment."); return true; }
                Drag.Click(s.part2Hamburger); return true;
            }
            if (s.part2BStep == 1) { int was = s.part2BStep; Drag.Click(s.part2Hamburger); if (s.part2BStep == was) s.ClickHamburger(); return true; }
            var p = Piece(); if (p == null || !M.isControllable) { Tell.Now("One moment."); return true; }
            _carry.Take(p.gameObject, Box - new Vector2(100f, 100f), Box + new Vector2(100f, 100f), "the box"); return true;
        }
    }
}
