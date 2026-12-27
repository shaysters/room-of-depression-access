using UnityEngine;

namespace RoomOfDepressionAccess
{
    // While the mod's help or settings are open the game waits: no key reaches it, and its time-limited games stand still,
    // the same way as under the game's own settings screen.
    internal static class Freeze
    {
        private static InputMaster _keys; private static MainGameView _view; private static bool _on, _control, _dialog; private static float _clock = 1f; private static int _till;
        internal static bool On => _on;
        internal static void Tick(bool open)
        {
            if (open && !_on) { _on = true; _control = false; _view = MainGameView.Instance; _dialog = Dialog(_view); _clock = Time.timeScale; }
            if (open)
            {
                Time.timeScale = 0f; // results and scenes that run on by themselves wait, too
                _till = Time.frameCount + 3;
                var g = GamepadCursor.Instance; var k = g != null ? g.inputMaster : null; // a new scene brings a new one
                if (k != null && (_keys == null || _keys.Pointer != k.Pointer)) { _keys = k; _keys.Disable(); }
            }
            if (!_on) return;
            if (open) { if (_view != null && _view.isControllable) { _control = true; _view.isControllable = false; } return; }
            // The key that closed the list has to be up again before the game may listen.
            if (Time.frameCount < _till || Closing()) { if (_view != null && _view.isControllable) { _control = true; _view.isControllable = false; } return; }
            _on = false; Time.timeScale = _clock;
            if (_keys != null) { _keys.Enable(); _keys = null; }
            // If the chapter ended meanwhile, control stays off, as the game wants it.
            if (_control && _view != null && (_dialog || !Dialog(_view))) _view.isControllable = true;
            _view = null;
        }
        // Only these keys can close a list. An arrow key that is down already may walk on at once.
        private static bool Closing() => In.GoHeld || In.Held(KeyCode.Space) || In.Held(KeyCode.Escape) || In.Held(KeyCode.Backspace) || In.Held(KeyCode.H) || In.Held(KeyCode.M);
        private static bool Dialog(MainGameView m) => m != null && (Shown(m.middleDialogCanvas) || Shown(m.middleDialogCanvas2) || Shown(m.chapterEndCanvas) || Shown(m.titleCanvas));
        private static bool Shown(Component c) => c != null && c.gameObject.activeInHierarchy;
    }
}
