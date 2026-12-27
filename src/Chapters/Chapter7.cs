using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Sleep: switch off the lights, then rub the thoughts away. They come faster than anyone can rub.
    internal sealed class Chapter7 : Chapter
    {
        protected override int Id => 7;
        private Stage7Main S => Main.Cast<Stage7Main>();
        private int _scene = -1, _step = -1; private readonly HashSet<System.IntPtr> _known = new HashSet<System.IntPtr>(); private bool _hint; private float _pull, _rub; private Stage7Bubble _now; private bool _said, _done;
        public override string Title => "";
        public override string Help => S.isPart2 ? "Hold Enter: rub away the thought you're on. Left and right: go to another thought.\ni: how many thoughts there are." : "Enter: flip a light switch. Hold down arrow: pull a cord.";
        private Stage7Switch Switch()
        {
            foreach (var w in S.GetComponentsInChildren<Stage7Switch>()) if (w.stepId == S.step) return w;
            return null;
        }
        private List<Stage7Bubble> Bubbles()
        {
            var l = new List<Stage7Bubble>(); foreach (var b in S.stage7Bubbles) if (b != null && !b.isEnd && b.gameObject.activeInHierarchy) l.Add(b);
            return l;
        }
        private static string Name(Stage7Bubble b) { var g = b.transform.Find("Image"); var im = g != null ? g.GetComponent<UnityEngine.UI.Image>() : null; string s = Pictures.Of(im != null && im.sprite != null ? im.sprite.name : ""); return s.Length > 0 ? s : "a thought"; }
        private static float Pan(Stage7Bubble b) => Mathf.Clamp(b.GetComponent<RectTransform>().anchoredPosition.x / 610f, -1f, 1f);
        public override string Look() => S.isPart2 ? "Moon lies in bed with her head on the pillow and her eyes closed. Colourful thought bubbles float around her head." : Pictures.Of("night" + S.step);
        public override string Status() => S.isPart2 ? Tell.Count(Bubbles().Count, "thought") + " around Moon." : Pictures.Of("night" + S.step);
        public override void Enter() { base.Enter(); _step = _scene = -1; _known.Clear(); _hint = false; _now = null; _said = _done = false; _pull = 0f; }
        public override void Leave() { if (_rub > 0f && Shown(Main)) { _rub = 0f; S.LeaveBrushAudio(); } }
        public override void Tick()
        {
            var s = S;
            if (!s.isPart2)
            {
                if (s.step != _scene) { _scene = s.step; if (Settings.Describe.On) Tell.Queue(Pictures.Of("night" + _scene)); }
                if (s.ifReactable && s.step != _step)
                {
                    var w = Switch(); if (w == null) return; _step = s.step;
                    Tell.Queue(w.switchType == Stage7Switch.SwitchType.pull ? "A lamp with a cord. Hold down arrow to pull it." : "A light switch. Press Enter.");
                }
                return;
            }
            if (!_said) { _said = true; Tell.Queue("The lights are out. Moon lies in bed."); }
            // The game counts a thought a moment before it shows it, so go by what is really there.
            var l = Bubbles(); _known.RemoveWhere(x => !l.Exists(b => b.Pointer == x));
            foreach (var b in l)
            {
                if (!_known.Add(b.Pointer)) continue;
                Sounds.Play(Sounds.Low, Pan(b), 1f, 0.6f);
                if (_now == null || _now.isEnd) { _now = b; Tell.Queue("A thought: " + Name(b) + "." + (_hint ? "" : " Hold Enter to rub it away.")); _hint = true; }
            }
        }
        public override bool Keys()
        {
            var s = S;
            if (!s.isPart2)
            {
                var w = Switch(); if (w == null || !s.ifReactable) return false;
                if (w.switchType == Stage7Switch.SwitchType.click) { if (In.Go) { Drag.Click(w.gameObject); Tell.Now("Click."); return true; } return false; }
                bool down = In.Held(KeyCode.DownArrow) || In.GoHeld; if (!down) _done = false;
                if (_done) return true; // the cord clicked, and the key is still down
                if (down)
                {
                    if (_pull <= 0f) Drag.Begin(w.gameObject);
                    _pull += Time.deltaTime; Drag.Move(w.gameObject, new Vector2(0f, -600f * Time.deltaTime));
                    if (w.dampDragingDistance >= 175f) { _pull = 0f; _done = true; Drag.End(w.gameObject); Tell.Now("Click."); }
                    return true;
                }
                if (_pull > 0f) { _pull = 0f; int before = s.step; bool ok = w.dampDragingDistance >= 160f; Drag.End(w.gameObject); Tell.Now(ok ? "Click." : "Not far enough. Hold it longer."); return true; }
                return false;
            }
            var l = Bubbles();
            int d = In.Down(KeyCode.RightArrow) || In.Down(KeyCode.DownArrow) ? 1 : In.Down(KeyCode.LeftArrow) || In.Down(KeyCode.UpArrow) ? -1 : 0;
            if (d != 0)
            {
                if (l.Count == 0) { Tell.Now("No thoughts right now."); return true; }
                int i = _now == null ? -1 : l.FindIndex(x => x.Pointer == _now.Pointer); _now = l[(i + d + l.Count) % l.Count]; _rub = 0f;
                Sounds.Play(Sounds.Low, Pan(_now), 1f, 0.5f); Tell.Now(Name(_now)); return true;
            }
            if (!In.GoHeld) { if (_rub > 0f) { _rub = 0f; s.LeaveBrushAudio(); } return false; }
            if (_now == null || _now.isEnd) { if (l.Count == 0) return true; _now = l[0]; _rub = 0f; Tell.Queue(Name(_now)); }
            if (_rub <= 0f) _now.OnStartScratching();
            _rub += Time.deltaTime; s.StartBrushAudio();
            var c = _now.GetComponent<CanvasGroup>(); if (c != null) c.alpha = 1f - _rub / 2f;
            if (_rub >= 1.6f * Settings.Slow) { _rub = 0f; _now.OnFinishScratching(); _now.gameObject.SetActive(false); _now = null; Sounds.Play(Sounds.High, 0f, 1f, 0.6f); }
            return true;
        }
    }
}
