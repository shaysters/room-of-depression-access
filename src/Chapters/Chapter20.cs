using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The dream: take three photos with a camera frame, then wake up.
    internal sealed class Chapter20 : Chapter
    {
        protected override int Id => 20;
        private Stage19Main S => Main.Cast<Stage19Main>();
        private int _pic = -1, _mark; private bool _in, _busy, _time; private string _face = ""; private readonly string[] _shots = new string[3]; private float _beep, _moon;
        protected override bool Playing => base.Playing || Shown(S.timeText);
        public override string Title => "";
        public override string Help => Photo ? "Arrow keys: move the camera frame. The clicks come from the side Moon is on; a high tone sounds when she's in the middle of the frame. Enter: take the photo.\nv: what's in front of the camera." : "Hold down arrow: let the dream fade and wake up.\nv: what you see.";
        private bool Photo => S.picIndex >= 1 && S.picIndex <= 3 && Shown(S.frame.gameObject);
        private static readonly string[] Scene =
        {
            "A picnic on a meadow. On a pink checked blanket sits a young man in a yellow and blue hoodie, and Moon leans back against him. Around them: a basket with flowers and a bottle, sandwiches, two mugs with hearts, and a little white cat.",
            "A bus with pink seats. Moon sleeps with her head on the shoulder of a young man in an orange hoodie, who looks down at her.",
            "A rainy night. A young man in a green jacket holds Moon close, under a big turquoise umbrella with yellow dots. They look into each other's eyes.",
        };
        private static readonly string[] Couple = { "s19_pic1_1", "s19_pic2_1", "s19_pic3_2" };
        private Il2CppSystem.Collections.Generic.List<RectTransform> Layers() => S.picIndex == 1 ? S.pic1Image : S.picIndex == 2 ? S.pic2Image : S.pic3Image;
        // Where Moon stands, seen from the middle of the frame, in the game's own units.
        private Vector2 Away()
        {
            foreach (var r in Layers()) foreach (var im in r.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                if (im.sprite != null && im.sprite.name == Couple[S.picIndex - 1]) { var d = im.rectTransform.TransformPoint(im.rectTransform.rect.center) - S.frame.position; float k = Mathf.Max(0.0001f, S.frame.lossyScale.x); return new Vector2(d.x, d.y) / k; }
            return Vector2.zero;
        }
        public override string Look()
        {
            if (Photo) return Scene[S.picIndex - 1];
            if (S.picIndex != 4 || S.progress < 1000f && !Shown(S.dream)) { string shot = _shots[2] ?? _shots[1] ?? _shots[0]; return shot != null && S.picIndex <= 4 ? "The photo you just took: " + shot + "." : ""; }
            float p = S.progress;
            return p < 1000f ? Dream() : Pictures.Of(Face());
        }
        private string Dream()
        {
            var l = new List<string>(); string[] n = { "First", "Second", "Third" }; for (int i = 0; i < 3; i++) l.Add(n[i] + ": " + (_shots[i] ?? "empty") + ".");
            return "A dream, in a big thought bubble. A living room with a blue sofa, green and yellow cushions and a white cat. Four pictures hang on the wall. The first three are the photos you took. " + string.Join(" ", l) + " In the fourth, Moon and the young man are bride and groom.";
        }
        private string Face() { var m = S.reality.transform.Find("Moon"); var im = m != null ? m.GetComponent<UnityEngine.UI.Image>() : null; return im != null && im.sprite != null && Shown(m.gameObject) ? im.sprite.name : ""; }
        public override string Status()
        {
            if (!Photo) return S.picIndex == 4 ? "The dream has faded by " + Mathf.RoundToInt(Mathf.Clamp01(S.progress / 3000f) * 100f) + " percent." : "";
            var a = Away(); string x = a.x > 120f ? "to the right" : a.x < -120f ? "to the left" : "", y = a.y > 120f ? "further up" : a.y < -120f ? "further down" : "";
            return "Photo " + S.picIndex + " of 3. " + (Middle(a) ? "Moon is in the middle of the frame." : "Moon is " + (x + (x.Length > 0 && y.Length > 0 ? " and " : "") + y) + ".");
        }
        private static string Shot(int n, bool mid, bool part)
        {
            string who = n == 1 ? "Moon and the young man at the picnic" : n == 2 ? "Moon asleep on the young man's shoulder in the bus" : "Moon and the young man under the umbrella";
            return mid ? who : part ? who + ", half out of the picture" : n == 1 ? "a piece of meadow at the picnic" : n == 2 ? "empty bus seats and a window" : "rain in the dark";
        }
        private static bool Middle(Vector2 a) => Mathf.Abs(a.x) <= 120f && Mathf.Abs(a.y) <= 120f;
        public override void Enter() { base.Enter(); _pic = -1; _mark = 0; _busy = false; _moon = 0; System.Array.Clear(_shots, 0, 3); }
        protected override void Finish() { Main.StageEndLogic(); } // to the credits
        public override void Leave() { PointerMove.Delta = Vector2.zero; }
        public override void Tick()
        {
            var s = S; if (Shown(s.timeText)) { if (!_time) { _time = true; string t = Ui.TextOf(s.timeText); Tell.Queue(Tell.Stop(Tell.Plain(Ui.Loc(t, t)))); } } else _time = false;
            if (_moon > 0f) { string f = Face(); if (f.Length > 0 && f != _face) { _face = f; if (Settings.Describe.On) Tell.Queue(Pictures.Of(f)); } }
            if (!M.isControllable) return;
            if (s.picIndex != _pic && (Photo || s.picIndex == 4 && Shown(s.dream)))
            {
                _pic = s.picIndex; _busy = false; _in = false;
                if (Photo) Tell.Queue("Photo " + _pic + " of 3." + (Settings.Describe.On ? " " + Scene[_pic - 1] : "") + (_pic == 1 ? " Move the camera frame with the arrow keys, and take the photo with Enter." : ""));
                else if (_pic == 4) Tell.Queue((Settings.Describe.On ? Look() + " " : "") + "Hold down arrow to wake up.");
            }
            if (s.picIndex != 4) return;
            if (s.progress >= 1000f && _moon < 1f) { _moon = 1f; _face = Face(); Tell.Queue("The dream drifts up and away." + (Settings.Describe.On ? " " + Pictures.Of(_face) : "")); }
        }
        public override bool Keys()
        {
            var s = S; PointerMove.Delta = Vector2.zero; if (!M.isControllable) return false;
            if (s.picIndex == 4)
            {
                if (!In.Held(KeyCode.DownArrow) && !In.Held(KeyCode.UpArrow)) return false;
                if (In.Letter(KeyCode.V) || In.Letter(KeyCode.I)) return false;
                s.progress += 420f * Time.deltaTime; int m = Mathf.FloorToInt(s.progress / 250f); if (m != _mark) { _mark = m; Sounds.Play(Sounds.Tick_, 0f, 0.7f + s.progress / 5000f, 0.4f); }
                return true;
            }
            if (!Photo || !Shown(s.frame.gameObject)) return false;
            var a = Away(); bool mid = Middle(a);
            if (In.Go)
            {
                if (_busy) return true; _busy = true; int n = s.picIndex; bool part = Mathf.Abs(a.x) < 420f && Mathf.Abs(a.y) < 420f;
                _shots[n - 1] = Shot(n, mid, part);
                Tell.Now("Click. " + (mid ? "Moon is right in the middle of the photo." : part ? "Moon is on the photo, but near its edge." : "Moon isn't on the photo, only what's around her."));
                s.StartCoroutine(s.TakePhoto()); return true;
            }
            if (In.X == 0 && In.Y == 0 || _busy) return false;
            if (In.Letter(KeyCode.V) || In.Letter(KeyCode.I)) return false;
            PointerMove.Delta = new Vector2(In.X, In.Y) * 420f * Time.deltaTime; _beep -= Time.deltaTime;
            if (mid != _in) { _in = mid; if (mid) Tell.Now("Moon is in the middle."); }
            if (_beep <= 0f) { _beep = 0.22f; Sounds.Play(mid ? Sounds.High : Sounds.Tick_, mid ? 0f : Mathf.Clamp(a.x / 300f, -1f, 1f), mid ? 1.2f : a.y > 120f ? 1.3f : a.y < -120f ? 0.75f : 1f, 0.5f); }
            return true;
        }
    }
}
