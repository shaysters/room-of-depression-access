using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Treatment: put cut-out pieces onto photos, one hobby after the other.
    internal sealed class Chapter16 : Chapter
    {
        protected override int Id => 16;
        private Stage15Main S => Main.Cast<Stage15Main>();
        private int _puzzle = -1, _wait; private readonly Carry _carry = new Carry(); private Stage15Puzzle _held;
        public override string Title => "";
        public override bool SayFirst => false;
        public override bool Holding => _carry.On;
        public override string Help => _carry.On ? "Arrow keys: carry the piece to the photo. The clicks come from the side the photo is on, higher when it's above you and lower when it's below. Over the photo the piece stops by itself. Enter: put it down. Backspace: put it back." : "Enter: pick up the cut-out piece, then carry it to the photo with the arrow keys.";
        private List<Stage15Puzzle> Pieces()
        {
            var l = new List<Stage15Puzzle>(); var s = S; if (s.puzzleId < 1 || s.puzzleId > s.puzzles.Count) return l;
            foreach (var z in s.puzzles[s.puzzleId - 1].GetComponentsInChildren<Stage15Puzzle>()) if (!z.isEnd) l.Add(z);
            return l;
        }
        private static string Name(Stage15Puzzle z)
        {
            foreach (var c in z.GetComponentsInChildren<UnityEngine.UI.Image>()) if (c.sprite != null && Pictures.Of(c.sprite.name).Length > 0) return Pictures.Of(c.sprite.name);
            return "a cut-out piece";
        }
        public override string Look()
        {
            var s = S; if (s.puzzleId < 1 || s.puzzleId > s.puzzles.Count) return ""; var on = new List<string>();
            foreach (var im in s.puzzles[s.puzzleId - 1].GetComponentsInChildren<UnityEngine.UI.Image>()) { var z = im.GetComponentInParent<Stage15Puzzle>(); if (im.sprite != null && im.sprite.name.StartsWith("s15_6_p") && (z == null || z.isEnd)) on.Add(Pictures.Of(im.sprite.name)); }
            on.RemoveAll(x => x.Length == 0); var l = Pieces();
            return "A photo, stuck up with blue tape. On it: " + (on.Count > 0 ? string.Join("; ", on) : "nothing yet") + "." + (l.Count > 0 ? " Beside it: " + Name(l[0]) + "." : "");
        }
        public override string Status() => "Photo " + S.puzzleId + " of " + S.puzzles.Count + ", " + S.score + " of 3 pieces on it.";
        public override void Enter() { base.Enter(); _puzzle = -1; _carry.Drop(); }
        public override List<Item> Items() { var l = new List<Item>(); if (_carry.On) return l; foreach (var z in Pieces()) { var x = z; l.Add(new Item(() => Name(x), () => { _held = x; _carry.Take(x.gameObject, new Vector2(x.Xmin, x.Ymin), new Vector2(x.Xmax, x.Ymax), "the photo"); })); } return l; }
        public override void Tick()
        {
            var s = S; if (s.puzzleId != _puzzle) { _puzzle = s.puzzleId; _carry.Drop(); _wait = 40; }
            int n = Pieces().Count; if (_wait == 0 || n == 0) return;
            if (_carry.On) _wait = 0; else if (--_wait == 0) { Nav.Index = 0; Tell.Queue("Photo " + s.puzzleId + " of " + s.puzzles.Count + " is empty. Three pieces belong on it, one after the other. " + Nav.Say(Items())); }
        }
        public override bool Keys()
        {
            if (!_carry.On) return false;
            if (In.Down(KeyCode.Backspace) || In.Down(KeyCode.Escape)) { _held.draging = false; _carry.PutBack(); Tell.Now("Put back."); return true; }
            if (!In.Go) return _carry.Move();
            bool over = _carry.Release();
            if (_held.isEnd) { Sounds.Play(Sounds.Good, 0f, 1f, 0.6f); var l = Items(); Tell.Now("It's on the photo. " + (l.Count > 0 ? "Next: " + Nav.Say(l) : "The photo is finished.")); }
            else { _carry.Home(); Tell.Now(over ? "It doesn't stay." : "That's beside the photo. It goes back."); }
            return true;
        }
    }
}
