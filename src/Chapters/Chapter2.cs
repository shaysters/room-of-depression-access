using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Greetings: drag words into the blanks of an answer. Each word is heavier than the last.
    internal sealed class Chapter2 : Chapter
    {
        protected override int Id => 2;
        private Stage2Main S => Main.Cast<Stage2Main>();
        private static readonly string[] Blank = { "first blank, a very short word", "second blank, a short word", "last blank, a long word" };
        private GameObject _held; private int _word, _blank; private readonly bool[] _full = new bool[3]; private float _hum; private bool _thought;
        public override string Title => "Put the words of your answer into the blanks.";
        public override bool Holding => _held != null;
        public override string Help => "Up and down: choose a word. Enter: pick it up.\nWith a word in hand, left and right choose the blank. Hold Enter to carry the word there. A tone rises as you come closer.\nBackspace: let go. The word stays where you left it.\nIf something makes you drop the word, pick it up again and go on.";
        public override string Look() => "Two office desks side by side. On the left Moon looks at a colleague's back; on the right sits the colleague with a ponytail and a pink sweater, her computer covered in sticky notes. Moon's empty grey speech bubble has three blanks in it.";
        public override string Status() => S.score + " of 3 words are in place." + (_held != null ? " You're holding " + Ui.TextOf(_held) + ". Chosen: " + Blank[_blank] + "." : "");
        public override void Enter() { base.Enter(); _held = null; _blank = 0; System.Array.Clear(_full, 0, 3); }
        public override List<Item> Items()
        {
            var l = new List<Item>(); var s = S;
            for (int i = 0; i < s.wordList.Count; i++)
            {
                var w = s.wordList[i]; int n = i;
                if (!w.gameObject.activeInHierarchy) continue;
                l.Add(new Item(() => "Word: " + Ui.TextOf(w.gameObject), () => Pick(n)));
            }
            return l;
        }
        private void Pick(int n)
        {
            _word = n; _held = S.wordList[n].gameObject; _blank = Mathf.Max(0, System.Array.IndexOf(_full, false)); Drag.Begin(_held);
            Tell.Now("Picked up " + Ui.TextOf(_held) + ". " + Tell.Stop(Blank[_blank]) + " Hold Enter to carry it there.");
        }
        // The game takes a word as soon as it is let go near its own blank, whatever the order. True: it is in place.
        private bool Let(bool speak, bool wait = false)
        {
            var g = _held; _held = null; if (g == null) return false;
            int before = S.score; string w = Ui.TextOf(g); Drag.End(g);
            if (S.score > before) { Sounds.Play(Sounds.Good, 0f, 1f, 0.7f); _full[_word] = true; if (wait) Tell.Queue(w + " is in place."); else Tell.Now(w + " is in place."); Nav.Index = 0; if (S.score < 3) Tell.Queue(Nav.Say(Items())); return true; }
            if (speak) Tell.Now("You let go of " + w + "."); return false;
        }
        public override void Tick()
        {
            var s = S;
            Watch(s.dialog1, "Colleague: "); Watch(s.dialog2); Watch(s.dialog3); Watch(s.dialog4);
            bool thought = s.dontBurdenDialog.activeInHierarchy && s.flashDontBurdenDialogTimer > 0f;
            if (thought && !_thought) { Sounds.Play(Sounds.Bad, 0f, 1f, 0.7f); Story.Urgent("A thought flashes up: " + Ui.TextOf(s.dontBurdenDialog)); if (_held != null) { string w = Ui.TextOf(_held); if (!Let(false, true)) Tell.Queue("You drop " + w + "."); } }
            _thought = thought;
            Watch(s.dontBurdenDialog2); Watch(s.dontBurdenDialog3);
        }
        public override bool Keys()
        {
            if (_held == null) return false;
            if (In.Down(KeyCode.Backspace) || In.Down(KeyCode.Escape)) { Let(true); return true; }
            int d = In.Down(KeyCode.RightArrow) || In.Down(KeyCode.DownArrow) ? 1 : In.Down(KeyCode.LeftArrow) || In.Down(KeyCode.UpArrow) ? -1 : 0;
            if (d != 0) { _blank = (_blank + d + 3) % 3; Tell.Now(Blank[_blank]); return true; }
            if (!In.GoHeld) return !In.Letter(KeyCode.V) && !In.Letter(KeyCode.I);
            var s = S; var r = _held.GetComponent<RectTransform>(); Vector2 to = s.fillList[_blank].GetComponent<RectTransform>().anchoredPosition, at = r.anchoredPosition;
            // The game slows the pointer for each word; carrying by key is slowed the same way.
            float speed = (s.score == 0 ? 240f : s.score == 1 ? 130f : 60f) * Settings.Ease;
            r.anchoredPosition = Vector2.MoveTowards(at, to, speed * Time.deltaTime);
            float left = Vector2.Distance(r.anchoredPosition, to); _hum -= Time.deltaTime;
            if (_hum <= 0f) { _hum = 0.3f; Sounds.Play(Sounds.Tick_, 0f, Mathf.Lerp(1.8f, 0.6f, left / 700f), 0.6f); }
            if (left < 5f) { if (!Let(false)) { Sounds.Play(Sounds.Bump, 0f, 1f, 0.6f); Tell.Now("It doesn't fit there."); } }
            return true;
        }
    }
}
