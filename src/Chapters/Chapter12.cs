using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Invitation: three jigsaws in a speech bubble, four by four pieces each.
    internal sealed class Chapter12 : Chapter
    {
        protected override int Id => 12;
        private Stage11Main S => Main.Cast<Stage11Main>();
        private int _part = -1, _cell, _wait; private Stage11Puzzle _held; private Vector2 _from;
        // Where the middle of each piece belongs on the board, picture by picture.
        private static readonly int[][] X =
        {
            new[] { -303, -102, 108, 297, -301, -110, 113, 332, -314, -111, 103, 340, -333, -80, 133, 345 },
            new[] { -289, -102, 100, 319, -301, -121, 116, 332, -314, -94, 140, 340, -333, -71, 132, 328 },
            new[] { -289, -102, 120, 319, -308, -82, 110, 329, -314, -78, 140, 352, -333, -71, 145, 328 },
        };
        private static readonly int[][] Y =
        {
            new[] { 240, 294, 280, 280, 44, 80, 85, 112, -127, -103, -103, -100, -275, -290, -297, -270 },
            new[] { 238, 294, 289, 271, 44, 79, 75, 112, -139, -117, -117, -100, -275, -300, -289, -267 },
            new[] { 238, 294, 282, 271, 62, 80, 68, 95, -127, -123, -106, -106, -275, -287, -278, -267 },
        };
        private static readonly string[][] What =
        {
            new[] { "plain grey wall", "plain grey wall", "brown hair and dark hair, side by side", "the back of a dark-haired head, and grey wall", "the top of a pillow and some dark hair", "a man's face with brown hair, looking down", "a yellow collar, and the face of a dark-haired man", "a shoulder in a brown shirt", "a woman's face with dark hair, on a pillow", "a purple shirt and white blanket", "a yellow sleeve, and hands holding a hand", "a brown shirt", "a corner of blanket, running out into a point", "white blanket", "white blanket", "blanket, and the edge of a brown shirt" },
            new[] { "blue sky", "blue sky", "a church tower with a cross, before blue sky", "blue sky, with the tip of a big fir", "sky and two fir trees", "sky, a small fir and the edge of a roof", "a church roof with a round window", "a big fir tree", "thick fir branches, above dark ground", "a church wall with an arched window", "a church door with a window beside it", "the wide lower part of a fir", "dark ground, running out into a point", "dark ground and the corner of a wall", "church steps on dark ground", "dark ground below a fir" },
            new[] { "plain grey, with a corner of a map", "a street at the top of a map", "map streets with houses, near the top edge", "plain grey, with the map's right corner", "plain grey, with the map's left edge", "a map with a little sign and a dot, where a red line starts", "a map with a red line that goes right and turns down", "plain grey, with the map's right edge", "plain grey, with a bit of the map's edge", "small map streets with houses", "a map with a red cross, where the red line ends", "the map's lower right edge", "plain grey, running out into a point", "a house at the bottom edge of the map", "the bottom edge of the map", "plain grey, with a bit of the map" },
        };
        public override string Title => "";
        public override bool SayFirst => false;
        public override bool Holding => _held != null;
        public override string Help => _held != null ? "Arrow keys: move over the board, four rows with four fields each. Enter: put the piece there. Backspace: put it back.\nv: what the pieces next to this field show." : "Up and down: go through the loose pieces. Enter: pick one up, then choose its field with the arrow keys.\ni: what's already on the board.";
        private List<Stage11Puzzle> All() { var l = new List<Stage11Puzzle>(); if (S.partId >= 1 && S.partId <= 3) foreach (var z in S.parts[S.partId - 1].GetComponentsInChildren<Stage11Puzzle>()) l.Add(z); return l; }
        private string Piece(int id) => What[S.partId - 1][id - 1];
        private static string Edge(int id)
        {
            int r = (id - 1) / 4, c = (id - 1) % 4; var l = new List<string>(); if (r == 0) l.Add("top"); if (r == 3) l.Add("bottom"); if (c == 0) l.Add("left"); if (c == 3) l.Add("right");
            return l.Count == 0 ? "Tabs on all sides" : "Smooth edge: " + string.Join(" and ", l);
        }
        private List<Stage11Puzzle> Loose() { var l = All(); l.RemoveAll(z => z.isEnd); return l; }
        // A field is taken when its piece is no longer loose.
        private bool Taken(int id) => !Loose().Exists(z => z.puzzleId == id);
        private string Field(int id) => "Row " + ((id - 1) / 4 + 1) + ", field " + ((id - 1) % 4 + 1) + ": " + (Taken(id) ? Piece(id) : "empty");
        public override string Look()
        {
            if (S.partId < 1 || S.partId > 3) return "";
            if (_held == null) return "A big speech bubble, cut into sixteen fields like a jigsaw. " + (16 - Loose().Count) + " pieces are in place, the others lie to the left and right.";
            var l = new List<string>(); int r = _cell / 4, c = _cell % 4;
            void Add(string n, int rr, int cc) { if (rr >= 0 && rr < 4 && cc >= 0 && cc < 4) { int id = rr * 4 + cc + 1; l.Add(n + ": " + (Taken(id) ? Piece(id) : "empty")); } }
            Add("Above", r - 1, c); Add("below", r + 1, c); Add("left", r, c - 1); Add("right", r, c + 1); return string.Join("; ", l) + ".";
        }
        public override string Status()
        {
            if (S.partId < 1 || S.partId > 3) return ""; var l = new List<string>(); for (int i = 1; i <= 16; i++) if (Taken(i)) l.Add(Field(i));
            return Tell.Count(Loose().Count, "piece") + " left. " + string.Join(". ", l) + ".";
        }
        public override void Enter() { base.Enter(); _part = -1; _held = null; _cell = 0; }
        public override List<Item> Items()
        {
            var l = new List<Item>(); if (_held != null || S.partId < 1 || S.partId > 3) return l;
            foreach (var z in Loose()) { var x = z; l.Add(new Item(() => Tell.Stop(Piece(x.puzzleId)) + " " + Edge(x.puzzleId), () => Take(x))); }
            return l;
        }
        private void Take(Stage11Puzzle z)
        {
            if (_wait > 0 || M.topDialogCanvas.IsTopDialogging() && !M.isControllable) { Tell.Now("One moment."); return; }
            _held = z; _from = z.GetComponent<RectTransform>().anchoredPosition; Drag.Begin(z.gameObject); Tell.Now("Picked up. " + Field(_cell + 1));
        }
        private void PutBack() { _held.GetComponent<RectTransform>().anchoredPosition = _from; Drag.End(_held.gameObject); if (!_held.isEnd) _held.GetComponent<RectTransform>().anchoredPosition = _from; _held = null; }
        public override void Tick()
        {
            var s = S; int p = s.partId;
            if (p != _part) { _part = p; _held = null; Nav.Index = 0; _wait = 30; }
            if (_wait > 0 && p >= 1 && p <= 3 && --_wait == 0 && Loose().Count > 0) Tell.Queue("A jigsaw in a speech bubble, picture " + p + " of 3. " + Loose().Count + " loose pieces. " + Nav.Say(Items()));
        }
        public override bool Keys()
        {
            if (_held == null) return false;
            int dx = In.Down(KeyCode.RightArrow) ? 1 : In.Down(KeyCode.LeftArrow) ? -1 : 0, dy = In.Down(KeyCode.DownArrow) ? 1 : In.Down(KeyCode.UpArrow) ? -1 : 0;
            if (dx != 0 || dy != 0)
            {
                int r = _cell / 4 + dy, c = _cell % 4 + dx; if (r < 0 || r > 3 || c < 0 || c > 3) { Sounds.Play(Sounds.Bump, dx * 0.6f, 1f, 0.5f); return true; }
                _cell = r * 4 + c; Tell.Now(Field(_cell + 1)); return true;
            }
            if (In.Down(KeyCode.Backspace) || In.Down(KeyCode.Escape)) { PutBack(); Tell.Now("Put back. " + Nav.Say(Items())); return true; }
            if (!In.Go) return false;
            if (Taken(_cell + 1)) { Tell.Now("There's already a piece."); return true; }
            var z = _held; int part = S.partId - 1; z.GetComponent<RectTransform>().anchoredPosition = new Vector2(X[part][_cell], Y[part][_cell]); Drag.End(z.gameObject);
            if (!z.isEnd) { z.GetComponent<RectTransform>().anchoredPosition = _from; _held = null; Sounds.Play(Sounds.Bump, 0f, 1f, 0.6f); Tell.Now("It doesn't fit there. " + Nav.Say(Items())); return true; }
            _held = null; Sounds.Play(Sounds.Good, 0f, 1f, 0.6f); var l = Items(); Tell.Now("It fits. " + (l.Count > 0 ? Nav.Say(l) : Pictures.Of("s11_p" + (part + 1) + "_finish"))); return true;
        }
    }
}
