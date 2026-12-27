using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Rest: bake a cake. Cut a mango, stir the cream, put cream on the cake.
    internal sealed class Chapter10 : Chapter
    {
        protected override int Id => 10;
        private Stage9BMain S => Main.Cast<Stage9BMain>();
        private int _part, _step, _creams, _turn; private float _beep; private bool _on;
        public override string Title => "";
        public override string Help => S.partId <= 1 ? "Left and right: move the knife. A high tone sounds while it's over the cutting line.\nHold down arrow: the knife goes up and then cuts down through the mango. If you let go too early, hold it again." : S.partId == 2 ? "Stir the cream: press up, right, down, left, again and again." : "Arrow keys: move the spatula over the cake. Cream lands by itself on every spot that has none yet, and each time a bright tone sounds. Soft low clicks only tell you which side the spatula is on.";
        public override string Look() => S.partId <= 1 ? "A mango on a blue cutting board, with a dashed line where it has to be cut. A hand holds a knife. Little bowls of flour and sugar stand around." : S.partId == 2 ? "A bowl of cream with a whisk in it." : "A round cake from above, and a hand with a spatula.";
        public override void Enter() { base.Enter(); _part = _step = 0; _creams = 0; _turn = -1; _on = false; }
        public override void Leave() { PointerMove.Delta = Vector2.zero; }
        private float Off() { var s = S; return s.hand1.anchoredPosition.x - (s.part1Line.anchoredPosition.x + 90f); }
        public override string Status() => S.partId <= 1 ? "Cut " + S.step + " of 5. " + Side() : S.partId == 2 ? "The cream is " + Mathf.RoundToInt(Mathf.Clamp01(S.spiralScore / 6f) * 100f) + " percent stirred." : Tell.Count(S.part3Creams.Count, "dab") + " of cream on the cake.";
        private string Side() { float o = Off(); return Mathf.Abs(o) < 30f ? "The knife is over the line." : "The line is to the " + (o > 0 ? "left." : "right."); }
        public override void Tick()
        {
            var s = S;
            if (s.partId != _part) { _part = s.partId; _step = 0; Tell.Queue(_part == 1 ? "A mango lies on the cutting board. Move the knife to the line, then hold down arrow to cut." : _part == 2 ? "Now the cream. Stir it: up, right, down, left, round and round." : _part == 3 ? "The cake is ready for its cream. Move the spatula over it with the arrow keys." : ""); }
            if (_part == 1 && s.step != _step && s.step < 6) { _step = s.step; Tell.Queue("Cut " + _step + " of 5. " + Side()); }
            if (_part == 3 && s.part3Creams.Count != _creams) { _creams = s.part3Creams.Count; Sounds.Play(Sounds.Good, Mathf.Clamp(s.hand3.anchoredPosition.x / 300f, -1f, 1f), 1f, 0.5f); }
        }
        public override bool Keys()
        {
            var s = S; PointerMove.Delta = Vector2.zero; float dt = Time.deltaTime;
            bool any = In.X != 0 || In.Y != 0;
            if (s.partId == 1)
            {
                if (!any) return false;
                float o = Off(); bool on = Mathf.Abs(o) < 30f; _beep -= dt;
                // Never jump over the line; the tone tells which side it's on.
                float dx = In.X * 220f * dt, dy = In.Y * 380f * dt;
                // The cut counts from above the mango, so holding down lifts the knife first.
                if (In.Y < 0 && s.part1Points.x == 0f) dy = on ? 900f * dt : 0f;
                PointerMove.Delta = new Vector2(dx, dy);
                if (In.X != 0 && (_beep <= 0f || on != _on)) { _beep = 0.18f; Sounds.Play(on ? Sounds.High : Sounds.Tick_, Mathf.Clamp(-o / 250f, -1f, 1f), on ? 1.3f : Mathf.Lerp(1.2f, 0.7f, Mathf.Abs(o) / 400f), 0.6f); }
                if (In.Down(KeyCode.DownArrow) && !on) { Sounds.Play(Sounds.Bump, 0f, 1f, 0.5f); Tell.Now(Side()); }
                _on = on; return true;
            }
            if (s.partId == 2)
            {
                int k = In.Down(KeyCode.UpArrow) ? 0 : In.Down(KeyCode.RightArrow) ? 1 : In.Down(KeyCode.DownArrow) ? 2 : In.Down(KeyCode.LeftArrow) ? 3 : -1;
                if (k < 0) return false;
                bool turn = _turn < 0 || k == (_turn + 1) % 4 || k == (_turn + 3) % 4; _turn = k;
                if (turn) { s.spiralSpeed = 0.1f; s.StartBrushAudio(); Sounds.Play(Sounds.Tick_, k == 1 ? 0.5f : k == 3 ? -0.5f : 0f, 0.7f + s.spiralScore / 8f, 0.5f); }
                else Sounds.Play(Sounds.Bump, 0f, 1f, 0.4f);
                return true;
            }
            if (s.partId == 3 && any) { PointerMove.Delta = new Vector2(In.X, In.Y) * 420f * dt; _beep -= dt; if (_beep <= 0f) { _beep = 0.3f; Sounds.Play(Sounds.Low, Mathf.Clamp(s.hand3.anchoredPosition.x / 300f, -1f, 1f), 1f, 0.25f); } return true; }
            return any;
        }
    }
}
