using RoomOfDepressionAccess.Speech;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RoomOfDepressionAccess
{
    // Group Activity: at the cinema, wear the same face as everybody else.
    internal sealed class Chapter8 : Chapter
    {
        protected override int Id => 8;
        private Stage8Main S => Main.Cast<Stage8Main>();
        private int _face; private KeyCode _key; private Stage8Button _held;
        private static readonly string[] Feel = { "calm", "afraid", "amused, laughing", "sad", "shocked" }, Mask = { "normal face", "afraid face", "laughing face", "sad face", "shocked face" };
        private static readonly KeyCode[] Arrows = { KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow };
        public override string Title => "At the cinema. When the others make a face, hold the same face. " + Where();
        public override string Help => "Hold an arrow key: put on that face. " + Where() + "\ni: how the others look now.";
        public override string Look() => "Moon sits in a dark cinema with red seats, a friend with a hair clip beside her and a girl in the row in front. Four round face buttons are at the side: laughing, sad, afraid and shocked.";
        public override string Status() => "The others look " + Feel[S.ranFace] + ". Moon has a " + (_held != null ? Mask[(int)_held.face] : Mask[0]) + ".";
        // The buttons lie in a cross; the arrow keys follow it.
        private Stage8Button At(KeyCode k)
        {
            var bs = S.GetComponentsInChildren<Stage8Button>(); if (bs.Length == 0) return null;
            var c = Vector3.zero; foreach (var b in bs) c += b.transform.position; c /= bs.Length;
            var dir = k == KeyCode.UpArrow ? Vector3.up : k == KeyCode.DownArrow ? Vector3.down : k == KeyCode.LeftArrow ? Vector3.left : Vector3.right;
            Stage8Button best = null; float top = -1e9f; foreach (var b in bs) { float v = Vector3.Dot(b.transform.position - c, dir); if (v > top) { top = v; best = b; } }
            return best;
        }
        internal int FaceAt(KeyCode k) { var b = At(k); return b == null ? -1 : (int)b.face; }
        private string Where()
        {
            string s = ""; string[] n = { "Up", "Down", "Left", "Right" };
            for (int i = 0; i < 4; i++) { var b = At(Arrows[i]); if (b != null) s += n[i] + ": " + Mask[(int)b.face].Replace(" face", "") + ". "; }
            return s.Trim();
        }
        public override void Enter() { base.Enter(); _face = 0; _held = null; }
        public override void Leave() { Up(); }
        private void Up() { if (_held == null) return; var b = _held; _held = null; ExecuteEvents.Execute(b.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerUpHandler); }
        public override void Tick()
        {
            int f = S.ranFace;
            if (f != _face) { _face = f; if (f != 0) { Sounds.Play(Sounds.High, 0.5f, 1f, 0.5f); Story.Urgent("The others look " + Feel[f] + "."); } else Tell.Queue("The others are calm again."); }
        }
        public override bool Keys()
        {
            if (_held != null && !In.Held(_key)) Up();
            foreach (var k in Arrows)
            {
                if (!In.Down(k)) continue;
                Up(); _held = At(k); _key = k; if (_held == null) return true;
                ExecuteEvents.Execute(_held.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
                bool ok = (int)_held.face == S.ranFace; Sounds.Play(ok ? Sounds.Good : Sounds.Tick_, 0f, 1f, 0.5f); Story.Urgent(Mask[(int)_held.face]);
                return true;
            }
            return false;
        }
    }
}
