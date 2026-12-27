using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Think: swipe through a friend's posts, and through one day after another.
    internal sealed class Chapter6 : Chapter
    {
        protected override int Id => 6;
        private Stage6Main S => Main.Cast<Stage6Main>();
        private int _page = -1, _loop = -1, _step = -1; private float _swipe; private bool _back, _hint;
        public override string Title => "";
        public override string Status() => Phone ? "Post " + Mathf.Clamp(S.page, 1, 3) + " of 3. " + (S.page >= 3 ? "This goes on by itself." : "Right arrow swipes on.") : S.currentStep % 5 == 1 ? "Press down arrow to scroll on." : "Moon is thinking. This goes on by itself.";
        public override string Help => "Right and left arrow: swipe to the next or previous post on the phone.\nDown arrow or Enter: scroll on, when the day goes by.\nv: describe what's shown.";
        private bool Phone => S.currentStep % 5 == 0 && S.loop == S.currentStep / 5 + 1; // one round of posts per ten years
        private string Post()
        {
            var s = S; int p = Mathf.Clamp(s.page, 1, 3); var t = s.phoneCube.transform.Find("Post" + p); if (t == null) return "";
            string name = Ui.TextOf(t.Find("NameText").gameObject); if (name.Length == 0) name = Ui.Loc("s6name" + p, "");
            string pic = Pictures.Of("post" + ((s.loop - 1) * 3 + p));
            return "Post by " + name + ". " + pic;
        }
        public override string Look() => Phone ? (S.currentStep == 0 ? "Moon sits on a bus and looks at her phone." : S.currentStep == 5 ? "Moon sits on the same bus with the same phone. Her hair is going grey and she has wrinkles." : "Moon sits on the same bus with the same phone. She's an old woman now, with white hair and glasses.") + " " + Post() : Pictures.Of("think" + S.currentStep);
        public override void Enter() { base.Enter(); _page = _loop = _step = -1; _swipe = 0f; _hint = false; }
        public override void Leave() { PointerMove.Delta = Vector2.zero; }
        public override void Tick()
        {
            var s = S;
            if (_swipe > 0f)
            {
                _swipe -= Time.deltaTime; PointerMove.Delta = new Vector2(_back ? 60f : -60f, 0f);
                if (_swipe <= 0f || (_back ? s.phoneCubeRotationY < 50f : s.phoneCubeRotationY > (s.page == 1 ? 40f : 130f))) { _swipe = 0f; PointerMove.Delta = Vector2.zero; s.EndDrag(); }
            }
            if (Phone && !s.nextSteping && (s.page != _page || s.loop != _loop)) { _page = s.page; _loop = s.loop; if (s.page <= 3) Tell.Queue(Post() + (_hint ? "" : " Press right arrow to swipe to the next post.")); _hint = true; }
            if (s.currentStep != _step)
            {
                _step = s.currentStep; string p = Pictures.Of("think" + _step);
                if (p.Length > 0 && Settings.Describe.On) Tell.Queue(p);
                if (_step % 5 == 1) Tell.Queue("Press down arrow to scroll on.");
            }
        }
        public override bool Keys()
        {
            var s = S; bool r = In.Down(KeyCode.RightArrow), l = In.Down(KeyCode.LeftArrow), d = In.Down(KeyCode.DownArrow) || In.Go;
            if (Phone && (r || l || d))
            {
                if (s.nextSteping || M.topDialogCanvas.IsTopDialogging() || _swipe > 0f || s.loopEnding) return true;
                if (l && s.page <= 1) { Tell.Now("This is the first post."); return true; }
                _back = l; _swipe = 1.5f; s.StartDrag(); return true;
            }
            if (!Phone && d && !s.nextSteping && s.currentStep % 5 == 1) { Tell.Now(s.currentStep == 1 ? "The pages fly off: 2027, 2032." : "The pages fly off: 2042, 2047, 2052."); s.NextStep(); return true; }
            return r || l || d;
        }
    }
}
