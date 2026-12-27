using System;
using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RoomOfDepressionAccess
{
    // One chapter's game. Active from the moment the game gives the player control until the closing words.
    internal abstract class Chapter : Place
    {
        // The arrow keys walk here; the letters still work on the way.
        protected static bool Walking => (In.Held(KeyCode.UpArrow) || In.Held(KeyCode.DownArrow) || In.Held(KeyCode.LeftArrow) || In.Held(KeyCode.RightArrow)) && !In.Letter(KeyCode.V) && !In.Letter(KeyCode.I);
        protected abstract int Id { get; }
        private bool _on;
        protected static MainGameView M => MainGameView.Instance;
        protected StageMain Main => M.stagePool.stageList[Id - 1];
        protected virtual bool Playing => M.isControllable;
        public override bool Active()
        {
            var m = M;
            if (m == null || m.stageId != Id || Shown(m.middleDialogCanvas) || Shown(m.middleDialogCanvas2) || Shown(m.chapterEndCanvas) || Shown(m.titleCanvas) || Shown(m.streamerSessionTitleCanvas)) return _on = false;
            return _on = _on || Playing;
        }
        protected static bool Shown(Component c) => c != null && c.gameObject.activeInHierarchy;
        protected static bool Shown(GameObject g) => g != null && g.activeInHierarchy;

        // Speech bubbles and other texts that appear by themselves during a game.
        private readonly Dictionary<int, string> _seen = new Dictionary<int, string>();
        protected void Watch(GameObject g, string who = "")
        {
            if (g == null) return;
            int id = g.GetInstanceID(); string s = g.activeInHierarchy ? Ui.TextOf(g) : "";
            if (_seen.TryGetValue(id, out string old) && old == s) return;
            _seen[id] = s;
            if (s.Length > 0) Story.Line(who + s);
        }
        public virtual void Skip() { Tell.Now("Skipped."); M.isControllable = false; Finish(); }
        // The game's own way on, through the tunnel with the notes. (StageEndLogic would leave the tunnel out, and says old filler lines in two chapters.)
        protected virtual void Finish() { Main.StageEnd(); }
        public override void Enter() { _seen.Clear(); }
    }

    // Picks up, carries and puts down the game's own draggable things, through the game's own drag code.
    internal static class Drag
    {
        private static PointerEventData Data(GameObject g)
        {
            var d = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, pointerDrag = g, pointerPress = g, dragging = true };
            var p = g.transform.position; d.position = new Vector2(p.x, p.y);
            return d;
        }
        public static void Begin(GameObject g) { ExecuteEvents.Execute(g, Data(g), ExecuteEvents.beginDragHandler); }
        public static void Move(GameObject g, Vector2 delta) { var d = Data(g); d.delta = delta; ExecuteEvents.Execute(g, d, ExecuteEvents.dragHandler); }
        public static void End(GameObject g) { ExecuteEvents.Execute(g, Data(g), ExecuteEvents.endDragHandler); }
        public static void DropOn(GameObject g, GameObject slot) { ExecuteEvents.Execute(slot, Data(g), ExecuteEvents.dropHandler); }
        public static void Click(GameObject g) { ExecuteEvents.Execute(g, Data(g), ExecuteEvents.pointerClickHandler); }
        // What the mouse would really hit there: a thing covered by something else can't be clicked.
        public static GameObject Top(Vector3 screen)
        {
            var d = new PointerEventData(EventSystem.current) { position = new Vector2(screen.x, screen.y) };
            var l = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(d, l);
            return l.Count > 0 ? l[0].gameObject : null;
        }
    }
}

namespace RoomOfDepressionAccess
{
    // Arrow keys as pointer movement: the game's own rules for moving hands, knives and phones stay in charge.
    [HarmonyLib.HarmonyPatch(typeof(GamepadCursor), nameof(GamepadCursor.GetDeltaValue))]
    internal static class PointerMove
    {
        public static Vector2 Delta;
        private static void Postfix(ref Vector2 __result) { if (Delta != Vector2.zero) __result = Delta; }
    }
}
