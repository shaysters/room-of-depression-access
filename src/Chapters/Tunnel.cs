using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Chapters 1 and 17: a straight road through a tunnel, again and again. The game's own arrow keys walk;
    // the guide says how far, which way the player faces, and clicks higher and higher towards the light.
    internal abstract class Tunnel : Chapter
    {
        protected const float From = -3.7f;
        protected abstract GameObject Player { get; }
        protected abstract Stage1Stick Stick { get; }
        protected abstract float End { get; }
        private int _mark; private float _lastZ;
        protected float Z => Player.transform.localPosition.z;
        private float Part => Mathf.Clamp01((Z - From) / (End - From));
        private float Yaw { get { float y = Player.transform.eulerAngles.y; return y > 180f ? y - 360f : y; } }

        public override string Title => "";
        public override string Help => "Hold up arrow: walk. Left and right arrow: step to the side.\nClicks get higher as you come closer to the light.\ng: walk by itself, and g or an arrow to stop.\nIf the mouse has turned you, the arrow keys face you straight ahead again.";
        public override void Enter() { base.Enter(); StopAuto(); _mark = 0; _lastZ = Z; Tell.Queue("You're in a tunnel, with light at the far end. Hold up arrow to walk."); }
        // Under a list the walk waits; the next step after it pushes again.
        public override void Leave() { if (Auto && M != null) Stick.stickVector = Vector2.zero; }
        public override string Look() => "A grey road tunnel. White arches curve over you one after another, a white dashed line runs along the middle of the road, and far ahead is a small, bright white exit.";
        public override string Status() => Mathf.RoundToInt(Part * 100f) + " percent through this tunnel. " + Facing();
        private string Facing() { float y = Yaw; return Mathf.Abs(y) < 15f ? "Facing the light." : Mathf.Abs(y) > 150f ? "Turned around." : "Turned to the " + (y < 0 ? "left." : "right."); }
        public override void Tick()
        {
            float z = Z;
            if (z < _lastZ - 10f) { _mark = Mathf.FloorToInt((z - From) / 3f); NewTunnel(); }
            _lastZ = z;
            int mark = Mathf.FloorToInt((z - From) / 3f);
            if (mark != _mark) { _mark = mark; Sounds.Play(Sounds.Tick_, 0f, 0.7f + Part, 0.6f); }
            // A brushed mouse or touchpad turns the walker. The arrow keys always mean straight ahead, back and to the sides.
            if ((In.X != 0 || In.Y != 0) && Mathf.Abs(Yaw) > 1f) Straight();
            AutoStep();
        }
        protected override void Finish() { Main.StageEndLogic(); }
        // Auto-walk: the same steps as the up arrow, only without holding it.
        protected bool Auto { get; private set; }
        protected virtual bool Halt() => false; // something worth stopping for is here
        protected virtual bool Paused => false;
        protected void StopAuto() { if (!Auto) return; Auto = false; Stick.stickVector = Vector2.zero; }
        private void Straight() { var e = Player.transform.eulerAngles; e.y = 0f; Player.transform.eulerAngles = e; }
        private void AutoStep()
        {
            if (!Auto) return;
            if (In.X != 0 || In.Y != 0) { StopAuto(); Tell.Queue("You walk yourself again."); return; }
            if (Halt()) { StopAuto(); return; }
            if (Mathf.Abs(Yaw) > 1f) Straight();
            Stick.stickVector = Paused ? Vector2.zero : new Vector2(0f, 1f);
        }
        protected virtual void NewTunnel() { Tell.Queue("Through the light, into another tunnel."); }
        public override bool Keys()
        {
            if (In.Letter(KeyCode.G)) { if (Auto) { StopAuto(); Tell.Now("Stopped."); } else { Auto = true; Straight(); Tell.Now("Walking towards the light."); } return true; }
            if (!In.Letter(KeyCode.F)) return Walking;
            Straight(); Tell.Now("Facing the light."); return true;
        }
    }

    internal sealed class Chapter1 : Tunnel
    {
        protected override int Id => 1;
        private Stage1Main S => Main.Cast<Stage1Main>();
        protected override GameObject Player => S.player;
        protected override Stage1Stick Stick => S.stage1Stick;
        protected override float End => 44f;
        private int _step;
        public override void Enter() { base.Enter(); _step = S.step; }
        protected override void NewTunnel()
        {
            // In the last tunnel Moon's eyes fall shut on the way, and the light is as far off as before.
            if (S.step == _step) { Tell.Queue("Your eyes fall shut for a moment. When they open, the light is far away again."); return; }
            _step = S.step; base.NewTunnel();
        }
    }

    internal sealed class Chapter17 : Tunnel
    {
        protected override int Id => 17;
        private Stage16Main S => Main.Cast<Stage16Main>();
        protected override GameObject Player => S.player;
        protected override Stage1Stick Stick => S.stage1Stick;
        protected override float End => 44f;
    }
}
