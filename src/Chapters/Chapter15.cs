using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // See a Doctor: sliding pictures. One field is empty, and only a piece next to it can move.
    internal sealed class Chapter15 : Chapter
    {
        protected override int Id => 15;
        private Stage14Main S => Main.Cast<Stage14Main>();
        private sealed class Tile { public Stage14PuzzleType2 A; public Stage14PuzzleType3 B; public int X => A != null ? A.currentX : B.currentX; public int Y => A != null ? A.currentY : B.currentY; public int GoX => A != null ? A.puzzleIdX : B.puzzleIdX; public int GoY => A != null ? A.puzzleIdY : B.puzzleIdY; public void Click() { if (A != null) A.Clicked(); else B.Clicked(); } }
        private int _puzzle = -1, _x = 1, _y = 1, _wait; private bool _skip, _done;
        private int Size => S.puzzleId <= 3 ? 3 : 2;
        private List<Tile> Tiles()
        {
            var l = new List<Tile>(); var s = S; var g = s.board != null ? s.board.gameObject : s.gameObject;
            foreach (var t in g.GetComponentsInChildren<Stage14PuzzleType2>()) l.Add(new Tile { A = t });
            foreach (var t in g.GetComponentsInChildren<Stage14PuzzleType3>()) l.Add(new Tile { B = t });
            return l;
        }
        private int No(Tile t) => (t.GoY - 1) * Size + t.GoX;
        public override string Title => "";
        public override string Help => "A sliding picture. Each piece has a number that says where it belongs: 1 is the top left field, then row by row.\nArrow keys: go over the board. Enter: slide this piece into the empty field, if it lies next to it.\ni: the whole board, row by row." + (Shown(S.skipButton) ? "\ns: skip this picture, as the game offers." : "");
        public override string Look() => S.puzzleId >= 1 && S.puzzleId <= 3 ? Pictures.Of("s14_3_" + S.puzzleId) + " The picture is cut into nine fields, and its pieces are mixed up." : "A picture cut into four fields, with its pieces mixed up.";
        private string Field(int x, int y)
        {
            foreach (var t in Tiles()) if (t.X == x && t.Y == y) return "Piece " + No(t) + (t.GoX == x && t.GoY == y ? ", in place" : "");
            return "Empty";
        }
        private string Board()
        {
            var l = new List<string>(); for (int y = 1; y <= Size; y++) { string r = "Row " + y + ": "; for (int x = 1; x <= Size; x++) { string f = "empty"; foreach (var t in Tiles()) if (t.X == x && t.Y == y) f = No(t).ToString(); r += f + (x < Size ? ", " : ""); } l.Add(r); }
            return string.Join(". ", l) + ".";
        }
        public override string Status() => Tiles().Count == 0 ? (S.puzzleId > 6 || _done && S.puzzleId == 6 ? "That was the last picture." : "The next picture is on its way.") : Board() + (Shown(S.skipButton) ? " The game offers to skip this picture: press s." : "");
        public override void Enter() { base.Enter(); _puzzle = -1; _skip = false; }
        public override void Tick()
        {
            var s = S;
            if (s.puzzleId != _puzzle) { _puzzle = s.puzzleId; _x = _y = 1; _wait = 40; _skip = _done = false; }
            if (_wait > 0 && Tiles().Count > 0 && --_wait == 0) Tell.Queue("A sliding picture, " + Size + " by " + Size + ", number " + (s.puzzleId > 3 ? s.puzzleId - 1 : s.puzzleId) + " of 5. " + (s.puzzleId <= 3 && Settings.Describe.On ? Pictures.Of("s14_3_" + s.puzzleId) + " " : "") + Board());
            bool k = Shown(s.skipButton); if (k && !_skip) Tell.Queue("The game now offers to skip this picture. Press s if you want that."); _skip = k;
            if (!_done && _wait == 0 && Tiles().Count > 0 && Tiles().TrueForAll(t => t.X == t.GoX && t.Y == t.GoY)) { _done = true; Tell.Queue("The picture is complete." + (s.puzzleId > 3 ? " " + Pictures.Of("s14_5_pz" + (s.puzzleId - 4)) : "")); }
        }
        public override bool Keys()
        {
            var s = S; if (Tiles().Count == 0) return false;
            if (In.Letter(KeyCode.S) && Shown(s.skipButton)) { Tell.Now("Skipped."); s.skipButton.SetActive(false); s.NextPuzzle(); return true; }
            int dx = In.Down(KeyCode.RightArrow) ? 1 : In.Down(KeyCode.LeftArrow) ? -1 : 0, dy = In.Down(KeyCode.DownArrow) ? 1 : In.Down(KeyCode.UpArrow) ? -1 : 0;
            if (dx != 0 || dy != 0)
            {
                if (_x + dx < 1 || _x + dx > Size || _y + dy < 1 || _y + dy > Size) { Sounds.Play(Sounds.Bump, dx * 0.6f, 1f, 0.5f); return true; }
                _x += dx; _y += dy; Tell.Now(Field(_x, _y)); return true;
            }
            if (!In.Go) return false;
            if (_done || !M.isControllable) return true;
            var t = Tiles().Find(z => z.X == _x && z.Y == _y); if (t == null) { Tell.Now("This is the empty field. Go to a piece next to it."); return true; }
            t.Click(); if (t.X == _x && t.Y == _y) { Sounds.Play(Sounds.Bump, 0f, 1f, 0.5f); Tell.Now("It can't move. The empty field isn't next to it."); return true; }
            string way = t.X > _x ? "right" : t.X < _x ? "left" : t.Y > _y ? "down" : "up"; bool ok = t.X == t.GoX && t.Y == t.GoY; Sounds.Play(ok ? Sounds.Good : Sounds.Tick_, 0f, 1f, 0.5f);
            Tell.Now("Piece " + No(t) + " slides " + way + (ok ? ", in place." : ".")); return true;
        }
    }
}
