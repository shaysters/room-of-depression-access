using System;
using System.Collections.Generic;
using HarmonyLib;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Reads the story: narration pages, thoughts at the top of the screen, chapter titles, picture scenes.
    internal static class Story
    {
        internal static string Last = "", Scene = ""; private static float _spoken = -10f; private static string _read = "";
        // For news that can't wait. A story line that was probably still being read is read once more after it.
        internal static void Urgent(string s) { Tell.Now(s); if (Time.unscaledTime - _spoken > Mathf.Min(6f, 0.5f + _read.Length / 15f)) return; _spoken = -10f; Tell.Queue(_read); }
        // Recordings are named after their lines. A line is voiced if its own recording was started a moment ago.
        private static readonly List<(string Text, float At)> Voices = new List<(string, float)>();
        internal static void Voiced(string key)
        {
            string t = Tell.Plain(Database.GetLocalizedText(key)); if (t.Length == 0) return;
            Voices.RemoveAll(v => v.Text == t || Time.unscaledTime - v.At > 30f); Voices.Add((t, Time.unscaledTime));
        }

        // One text on the screen. Says it once each time it appears.
        private sealed class Watch
        {
            private string _s = "", _next; private float _at;
            public void See(string now, float still = 0.08f)
            {
                now = Tell.Plain(now);
                if (now.StartsWith("It is a pen.")) now = ""; // the game's own filler text
                if (now == _s) { _next = null; return; }
                // For a moment the game still shows the line before; wait until the text stands still.
                if (now != _next) { _next = now; _at = Time.unscaledTime; return; }
                if (Time.unscaledTime - _at < still) return;
                _s = now; _next = null;
                if (now.Length > 0) Line(now);
            }
            public void Clear() { _s = ""; _next = null; }
        }

        // The actor only stands in for the text if the player can hear them, and they speak the language of the text.
        internal static bool ActorHeard
        {
            get
            {
                var a = AudioManager.instance; var g = Database.globalData; if (a == null || a.sfxVolume <= 0 || g == null) return false;
                return g.language == (g.voiceActing == 1 ? ClassHelper.Language.jp : ClassHelper.Language.en);
            }
        }

        internal static void Line(string s)
        {
            Last = s;
            bool voiced = Voices.Exists(v => (v.Text == s || s.EndsWith(": " + v.Text)) && Time.unscaledTime - v.At < 30f);
            if (voiced && ActorHeard && !Settings.ReadVoiced.On) { Plugin.Log.LogInfo("VOICED: " + s); return; }
            _spoken = Time.unscaledTime; _read = s; Tell.Queue(s);
        }
        internal static void Repeat() { Tell.Now(Last.Length > 0 ? Last : "Nothing to repeat yet."); }

        private static readonly Watch Splash = new Watch(), Mid = new Watch(), Mid2 = new Watch(), Top = new Watch(), Title = new Watch(), STitle = new Watch(), End = new Watch();
        private static bool _ready; internal static bool Ready; private static int _board = -1, _toneStep = -1; private static float _waits;

        internal static void Tick()
        {
            bool ready = false;
            var sv = StartView.Instance;
            if (sv != null)
            {
                var sp = sv.splashCanvas;
                if (Ui.Current(sp)) { Splash.See(Ui.TextOf(sp.uiText.gameObject)); ready |= sp.enabledToNextStep; } else Splash.Clear();
            }
            var m = MainGameView.Instance;
            if (m != null)
            {
                var a = m.middleDialogCanvas;
                if (On(a)) { Mid.See(Ui.TextOf(a.uiText.gameObject)); ready |= a.enabledToNextStep; } else Mid.Clear();
                var b = m.middleDialogCanvas2;
                if (On(b)) { Mid2.See(Ui.TextOf(b.uiText.gameObject)); ready |= b.enabledToNextStep; } else Mid2.Clear();
                var t = m.topDialogCanvas;
                if (On(t) && t.stringList.Count > 0) Top.See(t.uiText.text); else Top.Clear();
                var c = m.titleCanvas;
                if (On(c) && !m.isNewPhoto && string.IsNullOrEmpty(c.title) && !c.isGoingNextStep) { Title.See(Tell.Stop(Tell.Plain(c.uiText1.text)) + " " + Tell.Stop(Tell.Plain(c.uiText2.text))); ready |= c.enabledToNextStep; } else Title.Clear();
                var s = m.streamerSessionTitleCanvas;
                if (On(s)) STitle.See(Ui.TextOf(s.title.gameObject) + ". " + Ui.TextOf(s.subTitle.gameObject)); else STitle.Clear();
                // The card at the end of each of the game's four parts.
                var e = m.chapterEndCanvas;
                if (On(e) && On(e.titleText) && On(e.endText)) { End.See(Tell.Stop(Tell.Plain(e.titleText.text)) + " " + Tell.Stop(Tell.Plain(e.endText.text))); ready |= e.isClickable; } else End.Clear();
                Board(m.stageBoard);
            }
            if (ready && !_ready && Settings.Hints.On) Tell.Queue("Press Enter to go on.");
            if (ready && !_ready) Sounds.Play(Sounds.High, 0f, 1f, 0.5f);
            _ready = ready;
            // Picture scenes wait, too. Some steps go on by themselves at once: those stay silent.
            var sb = m != null ? m.stageBoard : null; bool waits = On(sb) && sb.storyBoardRuning && sb.isNextStepable;
            if (!On(sb) || !sb.storyBoardRuning) _toneStep = -1;
            if (!waits) _waits = 0f;
            else if (_toneStep != sb.step && (_waits += Time.deltaTime) > 0.3f)
            {
                _toneStep = sb.step; _waits = 0f;
                if (Settings.Hints.On) Tell.Queue("Press Enter to go on.");
                Sounds.Play(Sounds.High, 0f, 1f, 0.5f);
            }
            Ready = ready || m != null && On(m.stageBoard) && m.stageBoard.storyBoardRuning && m.stageBoard.isNextStepable;
        }

        private static bool On(Component c) => c != null && c.gameObject.activeInHierarchy;

        // Picture scenes: each step fades in one or more drawings.
        private static UnityEngine.UI.Text _clock; private static readonly Watch Clock = new Watch();
        private static readonly HashSet<string> Shown = new HashSet<string>();
        private static void Board(StoryBoard b)
        {
            if (!On(b) || !b.storyBoardRuning) { _board = -1; Shown.Clear(); Clock.Clear(); _clock = null; return; }
            // The opening has a clock in the corner. It is read when its digits stand still.
            if (_board < 0) foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Text>(true)) if (x.transform.parent != null && x.transform.parent.name == "Clock") _clock = x;
            if (On(_clock)) { string last = Last; Clock.See(_clock.text, 0.4f); Last = last; } // r still repeats the last line of the story
            if (b.step < _board) Shown.Clear();
            int key = b.step; if (key == _board) return;
            _board = key;
            var said = new List<string>();
            foreach (var ch in b.storyChains)
            {
                if (ch == null || ch.step != b.step || ch.graph == null || ch.action == ClassHelper.Transition.fadeOut || ch.action == ClassHelper.Transition.noTransitionOut) continue;
                foreach (var im in ch.graph.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                {
                    if (im.sprite == null) continue;
                    string d = Pictures.Of(im.sprite.name);
                    if (d.Length > 0 && Shown.Add(im.sprite.name)) said.Add(d);
                }
                if (ch.graph.name.StartsWith("Item") || ch.graph.name == "Clock") continue;
                string t = Ui.TextOf(ch.graph); if (t.Length > 0 && !t.EndsWith("kg")) Line(t);
            }
            if (said.Count == 0) return;
            // Whole sentences first, then the names of single things as one list.
            var things = said.FindAll(x => !x.EndsWith(".")); said.RemoveAll(x => !x.EndsWith(".")); if (things.Count > 0) said.Add(char.ToUpper(things[0][0]) + string.Join(", ", things).Substring(1) + ".");
            Scene = string.Join(" ", said);
            if (Settings.Describe.On) Tell.Queue(Scene);
        }

        // Enter (or Space) goes on wherever the game waits for a click or a swipe.
        internal static bool Advance(bool enter)
        {
            var sv = StartView.Instance;
            if (sv != null && Ui.Current(sv.splashCanvas)) { if (sv.splashCanvas.enabledToNextStep) sv.splashCanvas.NextStepButotnClick(); return true; }
            var m = MainGameView.Instance; if (m == null) return false;
            if (On(m.middleDialogCanvas)) { if (m.middleDialogCanvas.enabledToNextStep) m.middleDialogCanvas.NextStepButotnClick(); return true; }
            if (On(m.middleDialogCanvas2)) { if (m.middleDialogCanvas2.enabledToNextStep) m.middleDialogCanvas2.NextStepButotnClick(); return true; }
            var c = m.titleCanvas;
            if (On(c) && !m.isNewPhoto && !c.isGoingNextStep) { if (c.enabledToNextStep) c.Next(); return true; }
            var e = m.chapterEndCanvas;
            if (On(e)) { if (e.isClickable) { e.isClickable = false; e.End(); } return true; }
            var b = m.stageBoard;
            if (On(b) && b.storyBoardRuning) { if (enter && b.isNextStepable) b.NextStep(); return true; }
            return false;
        }
    }

    [HarmonyPatch(typeof(AudioManager), nameof(AudioManager.GetVOLength))]
    internal static class VoicePatch { private static void Postfix(ClassHelper.vo _ac) { if ((int)_ac > 0) Story.Voiced(_ac.ToString()); } }
    [HarmonyPatch(typeof(AudioManager), nameof(AudioManager.PlayVO), new[] { typeof(ClassHelper.vo), typeof(float), typeof(float), typeof(bool) })]
    internal static class PlayVoicePatch { private static void Postfix(ClassHelper.vo _ac) { if ((int)_ac > 0) Story.Voiced(_ac.ToString()); } }
}
