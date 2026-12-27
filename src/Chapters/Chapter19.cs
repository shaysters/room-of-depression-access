using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Learn to rest: draw five pictures, then fall asleep to sounds that ask to be touched at the right moment.
    internal sealed class Chapter19 : Chapter
    {
        protected override int Id => 19;
        private Stage18Main S => Main.Cast<Stage18Main>();
        private float _rub; private int _drawing = -2, _part, _hits; private bool _night; private readonly HashSet<System.IntPtr> _seen = new HashSet<System.IntPtr>(), _due = new HashSet<System.IntPtr>(); private readonly Dictionary<System.IntPtr, float> _wait = new Dictionary<System.IntPtr, float>();
        private static readonly string[] Names = { "bird", "frog", "water", "wind" };
        public override string Title => "";
        public override string Help => S.isPartB ? "Sounds of the night drift towards their places. A soft tone says that one is on its way, a high tone says it has arrived. Press Enter at the high tone to let it sound. Nothing is lost if you miss one." : "Hold Enter: draw, until the picture is done.\nv: what's on the page.";
        private Stage18Drawing Page() { var s = S; if (s.currentDrawingId < 0 || s.currentDrawingId >= s.drawings.Count) return null; var d = s.drawings[s.currentDrawingId].GetComponentInChildren<Stage18Drawing>(); return d != null && !d.isEnd ? d : null; }
        private string Picture()
        {
            foreach (var im in S.drawings[S.currentDrawingId].GetComponentsInChildren<UnityEngine.UI.Image>(true)) if (im.sprite != null && im.sprite.name.StartsWith("s18_drawing") && Pictures.Of(im.sprite.name).Length > 0) return Pictures.Of(im.sprite.name);
            return Pictures.Of("s18_drawing" + (S.currentDrawingId + 1));
        }
        public override string Look() => S.isPartB ? Pictures.Of("s18_b_1") + " It's dark, and little signs of birds, frogs, water and wind float over the picture." : "On the left Moon sits on a bus with orange seats and draws. On the right is her sketchbook. " + (_rub > 0.2f ? "The drawing slowly appears: " + Picture() : Page() == null && S.currentDrawingId >= 0 ? Picture() : "The page is empty.");
        public override string Status() => S.isPartB ? _hits + " sounds caught so far, of " + S.noteCount + "." : S.currentDrawingId < 0 ? "Moon opens her sketchbook." : Page() == null ? "This drawing is done." : "Drawing " + (S.currentDrawingId + 1) + ", " + Mathf.RoundToInt(Mathf.Clamp01(_rub / Need) * 100f) + " percent done.";
        private static float Need => 3.2f * Settings.Slow;
        public override void Enter() { base.Enter(); _drawing = -2; _night = false; _hits = 0; _rub = 0f; _seen.Clear(); _due.Clear(); _wait.Clear(); }
        public override void Leave() { if (Shown(Main) && !S.isPartB && S.isBrushAudio) S.LeaveBrushAudio(); }
        private List<Stage18Oto> Notes() { var l = new List<Stage18Oto>(); foreach (var o in S.otoParent.GetComponentsInChildren<Stage18Oto>()) l.Add(o); return l; }
        private static float Pan(Stage18Oto o) => Mathf.Clamp(o.targetPos.x / 900f, -1f, 1f);
        public override void Tick()
        {
            var s = S;
            if (!s.isPartB)
            {
                if (s.currentDrawingId != _drawing && Page() != null && M.isControllable) { _drawing = s.currentDrawingId; _rub = 0f; _part = 0; Tell.Queue(_drawing == 0 ? "An empty page in Moon's sketchbook. Hold Enter to draw." : "The page turns. A new, empty page."); }
                return;
            }
            if (!_night) { _night = true; Tell.Queue((Settings.Describe.On ? Pictures.Of("s18_b_1") + " " : "") + "Sounds drift through the night. Press Enter when you hear the high tone."); }
            foreach (var o in Notes())
            {
                var id = o.Pointer; if (_seen.Add(id)) Sounds.Play(Sounds.Tick_, Pan(o), 0.8f + 0.12f * o.id, 0.4f);
                if (!o.isCorrectlyClicked && o.time >= o.targetTime - 0.08f && _due.Add(id)) Sounds.Play(Sounds.High, Pan(o), 1f, 0.6f);
                // With more time switched on, a note rests at its place for a while before it fades.
                if (!o.isCorrectlyClicked && Settings.Ease > 1f && o.time > o.targetTime) { _wait.TryGetValue(id, out float w); if (w < (Settings.Ease - 1f) * 0.6f) { _wait[id] = w + Time.deltaTime; o.time = o.targetTime; } }
            }
        }
        public override bool Keys()
        {
            var s = S;
            if (s.isPartB)
            {
                if (!In.Go) return false;
                Stage18Oto best = null; foreach (var o in Notes()) if (!o.isCorrectlyClicked && (best == null || o.targetTime - o.time < best.targetTime - best.time)) best = o;
                if (best == null) return true;
                best.PressNoteTarget(); if (best.isCorrectlyClicked) _hits++; else Sounds.Play(Sounds.Bump, 0f, 1f, 0.4f);
                return true;
            }
            var d = Page();
            if (!In.GoHeld || d == null || !M.isControllable) { if (s.isBrushAudio) s.LeaveBrushAudio(); return In.GoHeld; }
            if (_rub <= 0f) d.OnStartScratching();
            _rub += Time.deltaTime; s.StartBrushAudio();
            int part = Mathf.FloorToInt(_rub / Need * 4f); if (part > _part && part < 4) { _part = part; Sounds.Play(Sounds.Tick_, 0f, 0.8f + 0.2f * part, 0.4f); }
            var c = d.scratchImage != null ? d.scratchImage.GetComponent<CanvasGroup>() ?? d.scratchImage.gameObject.AddComponent<CanvasGroup>() : null; if (c != null) c.alpha = 1f - Mathf.Clamp01(_rub / Need);
            if (_rub < Need) return true;
            string pic = Picture(); s.LeaveBrushAudio(); d.OnFinishScratching(); _rub = 0f; Sounds.Play(Sounds.Good, 0f, 1f, 0.6f); Tell.Now("The drawing is done: " + pic);
            return true;
        }
    }
}
