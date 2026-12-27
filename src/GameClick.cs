using HarmonyLib;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // A left click from the keyboard, for places where the game only asks "was the mouse button pressed?".
    internal static class GameClick
    {
        private static int _down = -9, _up = -9, _until = -9;
        public static bool Hold;
        public static void Press(int frames = 2) { _down = Time.frameCount + 1; _until = _down + frames; _up = _until; }
        internal static bool IsDown => Time.frameCount == _down;
        internal static bool IsHeld => Hold || Time.frameCount >= _down && Time.frameCount < _until;
        internal static bool IsUp => Time.frameCount == _up;
    }

    [HarmonyPatch(typeof(Input), nameof(Input.GetMouseButtonDown))]
    internal static class ClickDown { private static void Postfix(int button, ref bool __result) { if (button == 0 && GameClick.IsDown) __result = true; } }
    [HarmonyPatch(typeof(Input), nameof(Input.GetMouseButton))]
    internal static class ClickHeld { private static void Postfix(int button, ref bool __result) { if (button == 0 && GameClick.IsHeld) __result = true; } }
    [HarmonyPatch(typeof(Input), nameof(Input.GetMouseButtonUp))]
    internal static class ClickUp { private static void Postfix(int button, ref bool __result) { if (button == 0 && GameClick.IsUp) __result = true; } }

    // The mod moves through menus itself; the game's own highlight would act a second time on the same key.
    [HarmonyPatch(typeof(ListMenuView), "Move")]
    internal static class NoMenuMove { private static bool Prefix() => false; }
    [HarmonyPatch(typeof(ListMenuView), "Pressed")]
    internal static class NoMenuPress { private static bool Prefix() => false; }
    [HarmonyPatch(typeof(SettingUI), "Move")]
    internal static class NoSettingMove { private static bool Prefix() => false; }
}
