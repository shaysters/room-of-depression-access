using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;
using UnityEngine.UI;

namespace RoomOfDepressionAccess
{
    // Chapters 3 and 18: type numbers on a pad while thoughts cover its buttons.
    internal abstract class NumberPad : Chapter
    {
        // The task that is on the screen now: which one, its six digits, and how many are typed.
        protected abstract (int Id, string Digits, int Typed) Now3();
        protected abstract Transform Thoughts { get; }
        protected abstract GameObject Calm { get; }
        protected abstract GameObject PadRoot { get; }
        protected abstract bool CalmBusy { get; }
        protected abstract void PressCalm();
        protected virtual string CalmName => "Concentrate";
        private string _task = ""; private int _at = -1, _done, _bubbles; private bool _button, _was, _busy;
        public override string Title => "Type the numbers.";
        public override string Help => "Number keys: type the next digit.\ni: hear what's left to type.\nThoughts can cover a button, and then that digit doesn't work until the thought is gone.\nc: press the " + CalmName + " button, once it's there. It clears the thoughts away.";
        public override string Look() => "A computer screen with a table on it. A blue number pad with six buttons lies over the screen, and Moon's hands are on the keyboard. Sticky notes and a mouse lie beside it.";
        private static string Spell(string s) => string.Join(" ", s.ToCharArray());
        internal string Left() { var t = Now3(); return t.Digits == null || t.Digits.Length != 6 || t.Typed >= 6 ? "" : t.Digits.Substring(t.Typed); }
        public override string Status() => ToType() + (RedButton ? "The red button is there: press c." : "");
        private string ToType() { string l = Left(); return (l.Length > 0 ? "Type " + Spell(l) + ". " : "") + (Thoughts.childCount > 0 ? Tell.Count(Thoughts.childCount, "thought") + " in the way. " : ""); }
        // News comes while the player types, and every typed digit cuts it off. What was cut off is said once more after the digit.
        private string _news = ""; private float _newsAt = -10f;
        private void News(string s) { _news = s; _newsAt = Time.unscaledTime; Tell.Queue(s); }
        private void Echo(string s) { Tell.Now(s); if (Time.unscaledTime - _newsAt > 0.5f + _news.Length / 15f) return; _newsAt = -10f; Tell.Queue(_news); }
        private bool RedButton { get { var b = Calm.activeInHierarchy && !CalmBusy ? Calm.GetComponent<Button>() : null; return b != null && b.interactable; } }
        public override void Enter() { base.Enter(); _newsAt = -10f; _task = ""; _bubbles = 0; _button = _was = _busy = false; }
        public override void Tick()
        {
            if (!M.isControllable) return;
            var t = Now3(); string now = t.Id + ":" + t.Digits;
            if (now != _task && Left().Length > 0) { _task = now; Tell.Queue("Type " + Spell(Left()) + "."); }
            int b = Thoughts.childCount;
            if (b > _bubbles) Sounds.Play(Sounds.Low, Random.Range(-0.8f, 0.8f), Random.Range(0.8f, 1.2f), 0.35f);
            if (_bubbles == 0 && b > 0 && !_was) { _was = true; News("Thoughts start to drift over the number pad."); }
            _bubbles = b;
            bool busy = CalmBusy; if (_busy && !busy && Left().Length > 0) Tell.Queue("The number pad is free. " + ToType()); _busy = busy;
            bool on = Calm.activeInHierarchy;
            if (on && !_button) News("A red button appears: " + CalmName + ". Press c to press it.");
            _button = on;
        }
        private Button Pad(char c)
        {
            foreach (var b in PadRoot.GetComponentsInChildren<Button>()) if (Ui.TextOf(b.gameObject) == c.ToString()) return b;
            return null;
        }
        public override bool Keys()
        {
            if (In.Letter(KeyCode.C))
            {
                if (!Calm.activeInHierarchy) { Tell.Now("There's no such button yet."); return true; }
                var bt = Calm.GetComponent<Button>();
                if (bt != null && !bt.interactable) { Tell.Now("The button is broken."); return true; }
                if (CalmBusy) return true;
                PressCalm(); _newsAt = -10f; Tell.Now(CalmName + "!"); return true;
            }
            for (int d = 0; d <= 9; d++)
            {
                if (!In.Down(KeyCode.Alpha0 + d) && !In.Down(KeyCode.Keypad0 + d)) continue;
                if (!M.isControllable) { Echo("One moment."); return true; } // the last number is done, or the pad is busy
                var b = Pad((char)('0' + d));
                if (b == null) { Echo("There's no " + d + " on this pad."); return true; }
                string left = Left(); if (left.Length == 0) return true;
                var top = Drag.Top(b.transform.position);
                if (top != null && !top.transform.IsChildOf(b.transform))
                {
                    if (!top.transform.IsChildOf(Thoughts)) { Echo("One moment."); return true; }
                    string th = Ui.TextOf(top); if (th.Length == 0) th = Thought(top); if (th.Length > 0 && th.Replace(" ", "").TrimStart('0', '1', '2', '3', '4', '5', '6', '7', '8', '9').Length == 0) th = "";
                    Sounds.Play(Sounds.Bump, 0f, 1f, 0.6f); Echo(d + " is covered by a thought" + (th.Length > 0 ? ": " + Tell.Stop(th) : "."));
                    return true;
                }
                if (left[0] != '0' + d) { Sounds.Play(Sounds.Bad, 0f, 1f, 0.5f); Echo("Not " + d + ". Next is " + left[0] + "."); return true; }
                int task = Now3().Id; b.onClick.Invoke(); string rest = Left(); // after the sixth digit the next number is there at once
                if (rest.Length > 0 && Now3().Id == task) Echo(rest[0].ToString()); else { _done++; Sounds.Play(Sounds.Good, 0f, 1f, 0.6f); }
                return true;
            }
            return false;
        }
        private static string Thought(GameObject g) { var p = g.transform.parent; return p != null ? Ui.TextOf(p.gameObject) : ""; }
    }

    internal sealed class Chapter3 : NumberPad
    {
        protected override int Id => 3;
        private Stage3Main S => Main.Cast<Stage3Main>();
        protected override (int, string, int) Now3() { var s = S; var t = s.taskTextList[s.currentTaskId % 3].GetComponentInChildren<Stage3Task>(); return t == null ? (0, "", 0) : (s.currentTaskId, t.taskContent, t.taskStringIndex); }
        protected override Transform Thoughts => S.bubbleParent.transform;
        protected override GameObject Calm => S.buttonConcentrate;
        protected override GameObject PadRoot => S.numberPad;
        protected override bool CalmBusy => S.isDuringConcentrateButtonAnimation;
        protected override void PressCalm() { S.ConcentrateButtonClick(); }
    }
}
