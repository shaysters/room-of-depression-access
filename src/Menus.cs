using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;
using UnityEngine.UI;

namespace RoomOfDepressionAccess
{
    internal static class Ui
    {
        public static bool Current(ControlableUI u) { var m = UIManager.Instance; return m != null && u != null && m.IsCurrentUI(u); }
        public static string TextOf(GameObject g)
        {
            if (g == null) return "";
            foreach (var t in g.GetComponentsInChildren<Text>()) if (!string.IsNullOrWhiteSpace(t.text)) return Tell.Plain(t.text);
            foreach (var t in g.GetComponentsInChildren<SuperTextMesh>()) if (!string.IsNullOrWhiteSpace(t.text) && !t.text.StartsWith("This script uses Super")) return Tell.Plain(t.text);
            return "";
        }
        public static string Loc(string key, string fallback) { string s = null; try { s = Database.GetLocalizedText(key); } catch { } return string.IsNullOrWhiteSpace(s) || s == key && key != fallback ? fallback : Tell.Plain(s); }
        public static List<Item> Buttons(ListMenuView v)
        {
            var l = new List<Item>();
            if (v == null || v.buttonList == null) return l;
            for (int i = 0; i < v.buttonList.Count; i++)
            {
                var b = v.buttonList[i];
                if (b == null || !b.gameObject.activeInHierarchy) continue;
                string s = TextOf(b.gameObject); if (s.Length == 0) s = b.name;
                l.Add(new Item(s + (b.interactable ? "" : ", locked"), () => { if (b.interactable) b.onClick.Invoke(); else Tell.Now("Locked."); }));
            }
            return l;
        }
    }

    internal sealed class StartMenu : Place
    {
        public override bool Active() => StartView.Instance != null && Ui.Current(StartView.Instance.startCanvas);
        public override string Title => "Room of Depression, main menu";
        public override List<Item> Items()
        {
            var c = StartView.Instance.startCanvas; var l = Ui.Buttons(c.listMenuView);
            var s = c.streamerCheckBox;
            if (s != null && s.gameObject.activeInHierarchy)
                l.Add(new Item(() => Ui.Loc("RoomOfDepressionForStreamer", "For Streamer") + ": " + (Database.globalData.isStreamer ? Ui.Loc("on", "On") : Ui.Loc("off", "Off")), () => { s.Clicked(); Tell.Now(Database.globalData.isStreamer ? Ui.Loc("on", "On") : Ui.Loc("off", "Off")); }));
            return l;
        }
    }

    internal sealed class ChapterSelect : Place
    {
        public override bool Active() => StartView.Instance != null && Ui.Current(StartView.Instance.stageSelectCanvas);
        public override string Title => Ui.Loc("Stage Select", "Select Chapter");
        public override List<Item> Items()
        {
            var l = new List<Item>();
            foreach (var it in Ui.Buttons(StartView.Instance.stageSelectCanvas.stageSelectMenu))
            {
                var m = System.Text.RegularExpressions.Regex.Match(it.Label(), @"^(\d+)\s*[.:]\s*(.*)$"); string name = m.Groups[2].Value;
                l.Add(m.Success ? new Item("Episode " + m.Groups[1].Value + (name.Trim('?', '\uFF1F', ' ').Length == 0 ? ", not reached yet" : ", " + name), name.Trim('?', '\uFF1F', ' ').Length == 0 ? () => Tell.Now("Not reached yet.") : it.Act) : it);
            }
            return l;
        }
        public override void Back() { UIManager.Instance.GoBack(); }
    }

    internal sealed class PauseMenu : Place
    {
        public override bool Active() => MainGameView.Instance != null && Ui.Current(MainGameView.Instance.inGameMainMenuUI);
        public override string Title => "Pause menu";
        public override List<Item> Items()
        {
            var l = new List<Item>();
            foreach (var b in MainGameView.Instance.inGameMainMenuUI.GetComponentsInChildren<Button>()) { var c = b; l.Add(new Item(Ui.TextOf(b.gameObject), () => c.onClick.Invoke())); }
            return l;
        }
        public override void Back() { UIManager.Instance.GoBack(); }
    }

    // The game's own settings screen, driven through its own values.
    internal sealed class SettingsScreen : Place
    {
        private static SettingUI S => UIManager.Instance != null ? UIManager.Instance.settingUI : null;
        public override bool Active() => Ui.Current(S);
        public override string Title => Ui.Loc("Settings", "Settings");
        public override string Help => "Left and right: change the chosen setting.\nEscape: save and close.";
        private static Item Slide(string name, Slider s) => new Item(() => name + ": " + s.value + " of " + s.maxValue, null, d => { s.value = Mathf.Clamp(s.value + d, s.minValue, s.maxValue); S.OnSettingChange(); });
        private static string V(Il2CppSystem.Collections.Generic.List<string> l, int i) => i >= 0 && i < l.Count ? Ui.Loc(l[i], l[i]) : "";
        private static int W(int v, int n) => (v + n) % n;
        // The game goes on under its settings, and on closing it puts the player's control back to what it was on opening.
        // If a chapter's game began meanwhile, that would take the control away for good. So: remember that it was given.
        internal static void KeepControl()
        {
            var s = S; var m = MainGameView.Instance; if (s == null || m == null || !m.isControllable) return;
            s.originalIsControllable = true; m.isControllable = false;
        }
        public override void Tick() { KeepControl(); }
        public override List<Item> Items()
        {
            var s = S; var l = new List<Item>
            {
                Slide("Music volume", s.bgmSlider), Slide("Sound volume", s.vfxSlider),
                new Item(() => Ui.Loc("Language", "Language") + ": " + V(s.languageListItems, s.languageValue), null, d => { s.languageValue = W(s.languageValue + d, s.languageListItems.Count); s.OnSettingChange(); }),
                new Item(() => Ui.Loc("VoiceActing", "Voice Acting") + ": " + V(s.voiceActingListItems, s.voiceActingValue), null, d => { s.voiceActingValue = W(s.voiceActingValue + d, s.voiceActingListItems.Count); s.OnSettingChange(); }),
                new Item(() => Ui.Loc("WindowMode", "Window Mode") + ": " + V(s.fullScreenListItems, s.fullScreenValue), null, d => { s.fullScreenValue = W(s.fullScreenValue + d, s.fullScreenListItems.Count); s.OnSettingChange(); }),
                new Item(() => Ui.Loc("Resolution", "Resolution") + ": " + V(s.resolutionListItems, s.resolutionValue), null, d => { s.resolutionValue = W(s.resolutionValue + d, s.resolutionListItems.Count); s.OnSettingChange(); }),
                Slide(Ui.Loc("cursorSensitivity", "Cursor Sensitivity"), s.sensitivitySlider),
            };
            if (s.titleButton.gameObject.activeInHierarchy) l.Add(new Item(Ui.Loc("BackToMenu", "Back to Menu"), s.OnTitleButtonPressed));
            l.Add(new Item(Ui.Loc("back", "Back"), Back));
            return l;
        }
        public override void Back() { UIManager.Instance.GoBack(); Tell.Now("Settings closed."); }
    }

    [HarmonyLib.HarmonyPatch(typeof(SettingUI), nameof(SettingUI.OnRemoveUI))]
    internal static class SettingsClosing { private static void Prefix() { SettingsScreen.KeepControl(); } }

    // The wall of photos: opened from the main menu, and after a chapter that gave a new one.
    internal sealed class Gallery : Place
    {
        private static PhotoCollection P
        {
            get
            {
                if (StartView.Instance != null) return StartView.Instance.photoCollection;
                var m = MainGameView.Instance; return m != null && m.isNewPhoto ? m.photoCollection : null;
            }
        }
        private static PhotoCollection _p; private bool _photo, _was;
        public override void Enter() { _photo = _was = false; }
        // Space and Backspace close a photo in the game as well, sometimes before the mod sees the key, so last frame counts too.
        public override bool Keys()
        {
            bool open = _was || _p.isShowingWallGraph; _was = _p.isShowingWallGraph;
            if (!open) return false;
            if (In.Down(KeyCode.Escape) || In.Down(KeyCode.Backspace)) _photo = true;
            bool go = In.Go; if (!go && In.X == 0 && In.Y == 0) return false;
            if (_p.isShowingWallGraph) _p.HideWallGraph(); _was = false; if (go) Tell.Now("Photo closed."); return go;
        }
        public override bool Active()
        {
            var p = P; if (p == null || !p.gameObject.activeInHierarchy) return false;
            if (StartView.Instance != null && !Ui.Current(p)) return false;
            _p = p; return true;
        }
        public override string Title => StartView.Instance != null ? Ui.Loc("gallery", "Gallery") : "New photo in the gallery";
        public override List<Item> Items()
        {
            var l = new List<Item>(); var p = _p;
            if (StartView.Instance == null) l.Add(new Item("Continue", () => { if (p.button.activeInHierarchy) p.NextChapter(); else Tell.Now("One moment."); }));
            for (int i = 0; i < p.photoes.Count; i++)
            {
                var f = p.photoes[i]; int id = i;
                l.Add(new Item(() => "Photo " + (id + 1) + (f.isGet ? "" : ", not found yet"), () =>
                {
                    if (!f.isGet) { Tell.Now("Not found yet."); return; }
if (In.Down(KeyCode.Space)) { _later = id; _at = Time.frameCount + 4; } else Show(id);
                }));
            }
            if (StartView.Instance != null) l.Add(new Item(Ui.Loc("back", "Back"), Back));
            return l;
        }
        private int _later, _at = -1;
        // The game's own Space would close a photo that opens in the same moment.
        public override void Tick() { if (_at >= 0 && Time.frameCount >= _at) { _at = -1; Show(_later); } }
        private static void Show(int id) { _p.photoes[id].Click(); string d = id < _p.thumbnails.Count ? Pictures.Of(_p.thumbnails[id].name) : ""; Tell.Now(d.Length > 0 ? d : "A photo."); }
        public override void Back()
        {
            // The game closes the photo by itself on some of these keys; the gallery stays open either way.
            if (_photo || _p.isShowingWallGraph) { _photo = false; if (_p.isShowingWallGraph) _p.HideWallGraph(); Tell.Now("Photo closed."); }
            else if (StartView.Instance != null) UIManager.Instance.GoBack();
        }
    }
}
