using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Smile: scroll through a day, hour by hour, until the evening's messages.
    internal sealed class Chapter9 : Chapter
    {
        protected override int Id => 9;
        private Stage9Main S => Main.Cast<Stage9Main>();
        private float _click, _look; private readonly HashSet<string> _said = new HashSet<string>(); private bool _open, _crying, _opened; private readonly List<(GameObject On, string Text)> _notes = new List<(GameObject, string)>();
        public override bool SayFirst => false;
        // What has come in, for reading again: the morning's notices, and from the evening on only Luna's message.
        public override List<Item> Items() { var l = new List<Item>(); var s = S; var from = _notes.Exists(n => n.On == s.secondPhoneConversation) ? s.secondPhoneConversation : _notes.Exists(n => n.On == s.phoneC) ? s.phoneC : null; foreach (var n in _notes) if (from == null || n.On == from) l.Add(new Item(n.Text)); return l; }
        public override string Title => "Moon's day goes by. Hold down arrow to scroll on.";
        public override string Help => "Hold down arrow: scroll through the day.\nUp and down: read the messages again, once the evening's scrolling is over. Up arrow also works before that.\nEnter: open the message.";
        public override string Status() => Message && !_opened ? "Press Enter to open Luna's message." : S.ableToScroll ? "The day goes on. Hold down arrow to scroll." : "This goes on by itself.";
        public override string Look() { var n = Middle(); return n.Length > 0 ? Pictures.Of(n) : _pic.Length > 0 ? Pictures.Of(_pic) : ""; }
        private string _pic = "";
        // The drawing that is on the screen right now, nearest to its middle.
        private static string Clock(string n) { int i = n.LastIndexOf('_'); string d = i > 0 ? n.Substring(i + 1) : ""; return d.Length >= 4 ? d.Substring(0, 2) + ":" + d.Substring(2, 2) + ". " : ""; }
        private string Middle()
        {
            string best = ""; float d = Screen.height * 0.35f;
            foreach (var im in S.GetComponentsInChildren<UnityEngine.UI.Image>())
            {
                if (im.sprite == null || !im.sprite.name.StartsWith("s9_") || im.color.a < 0.3f || Pictures.Of(im.sprite.name).Length == 0) continue;
                var r = im.rectTransform; float y = Mathf.Abs(r.TransformPoint(r.rect.center).y - Screen.height / 2f); if (Canvas(im)) y = Mathf.Abs(UnityEngine.RectTransformUtility.WorldToScreenPoint(Camera.main, r.TransformPoint(r.rect.center)).y - Screen.height / 2f);
                if (y < d) { d = y; best = im.sprite.name; }
            }
            return best;
        }
        private static bool Canvas(UnityEngine.UI.Image im) { var c = im.canvas; return c != null && c.renderMode != RenderMode.ScreenSpaceOverlay; }
        public override void Enter() { base.Enter(); _pic = ""; _look = 0f; _said.Clear(); _notes.Clear(); _open = _crying = _opened = false; }
        private bool Message => Shown(S.phoneC) && !S.ableToScroll && Shown(S.secondPhoneNotifications);
        // Each notice on a phone has a name, a text and a time.
        private void Phone(GameObject g, string whose, bool cut = false)
        {
            if (!Shown(g)) return;
            var notes = new List<(Transform At, string Name, string Text, string Time)>();
            foreach (var t in g.GetComponentsInChildren<UnityEngine.UI.Text>())
            {
                string s = Tell.Plain(t.text); if (s.Length == 0 || t.color.a < 0.3f) continue;
                var p = t.transform; while (p != null && p != g.transform && !p.name.StartsWith("Notification") && p.name != "Dialog" || p != null && p.name == "Notifications") p = p.parent;
                if (p == null || p == g.transform) continue;
                int i = notes.FindIndex(x => x.At == p); if (i < 0) { i = notes.Count; notes.Add((p, "", "", "")); }
                var n = notes[i]; if (t.name == "Time") n.Time = s; else if (t.name == "Name" || t.transform.parent.name == "Name") n.Name = s; else n.Text = s; notes[i] = n;
            }
            foreach (var n in notes)
            {
                if (n.Text.Length == 0 || !_said.Add(g.name + n.Name + n.Text)) continue;
                string text = n.Text; if (cut) { var w = text.Split(' '); if (w.Length > 6) text = string.Join(" ", w, 0, 6) + "..."; }
                string all = n.Name + ", " + n.Time + ": " + text; _notes.Add((g, all)); Story.Last = all; Nav.Index = Items().Count - 1;
                Tell.Queue((whose.Length > 0 && _said.Add("phone " + whose) ? whose + ": " : "") + all);
            }
        }
        public override void Tick()
        {
            var s = S;
            _look -= Time.unscaledDeltaTime; if (_look <= 0f) { _look = 0.25f; string p = Middle(); if (p.Length > 0 && p != _pic) { bool first = _pic.Length == 0; _pic = p; if (Settings.Describe.On && !first) Tell.Queue(Clock(p) + Pictures.Of(p)); } }
            Phone(s.phoneA, "On Moon's phone"); Phone(s.phoneB, "On Luna's phone"); if (!Shown(s.secondPhoneConversation)) Phone(s.phoneC, "On Moon's phone, a new message", true); else Phone(s.secondPhoneConversation, "");
            if (Message && !_open) { _open = true; Tell.Queue("Press Enter to open Luna's message."); }
            if (Shown(s.moonCry) && !_crying) { _crying = true; if (Settings.Describe.On) Tell.Queue(Pictures.Of("s9_5")); }
        }
        public override bool Keys()
        {
            var s = S;
            if (s.ableToScroll && In.Held(KeyCode.DownArrow))
            {
                if (M.topDialogCanvas.IsTopDialogging()) return true;
                s.speed = -14f; _click -= Time.deltaTime; if (_click <= 0f) { _click = 0.35f; Sounds.Play(Sounds.Tick_, 0f, 1f, 0.35f); }
                return true;
            }
            if (In.Go && Message && !_opened) { _opened = true; s.OpenSecondPhone(); return true; }
            return false;
        }
    }
}
