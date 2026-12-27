using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The tunnel after most chapters: notes, and sometimes pictures, hang on its walls.
    internal sealed class Corridor : Tunnel
    {
        protected override int Id => M.stageId;
        private static Stage1Main S => M.stagePool.stageList[0].Cast<Stage1Main>();
        protected override GameObject Player => S.player;
        protected override Stage1Stick Stick => S.stage1Stick;
        protected override float End => 44f;
        private const float Reach = 9f;
        private sealed class Spot { public GameObject G; public Vector3 At; public bool Photo, Read, Said, Stopped; public float Ping; }
        private readonly List<Spot> _spots = new List<Spot>(); private int _step = -1; private bool _open; private float _find;

        public override bool Active()
        {
            if (M == null || M.stageId <= 1 || M.stagePool == null) return false;
            var a = S.stage1Arena; if (!Shown(a) || !Shown(S)) return false; // the scenery stays on in the next chapter, its controller does not
            return base.Active();
        }
        public override string Help => "Hold up arrow: walk. Left and right arrow: step to the side.\nNotes hang on the walls. You hear a tone from the side they're on. When one is beside you, Enter reads it, and Enter again puts it away.\nn: read the notes you've already found once more.\ni: how far it is, and where the next note hangs.\ng: walk by itself to the next note, picture or light. g again or an arrow stops.\nIf the mouse has turned you, the arrow keys face you straight ahead again.";
        // The light at the end of the last tunnel, with the card or the words that follow it.
        protected override void Finish() { StopAuto(); S.step = 99; S.NextStep(); }
        public override void Enter() { base.Enter(); _step = -1; _open = false; }
        public override string Look()
        {
            var s = Near(); return S.isShowingWallGraph ? Shown(S.wallGraphUI) ? Open() : "A sheet with handwriting, held close." : base.Look() + (_spots.Count > 0 ? (_spots[0].Photo ? " Photos hang on the walls." : " Notes hang on the walls.") : "") + (s != null ? " One is right here, on the " + Side(s) + "." : "");
        }
        private string Side(Spot s) => s.At.x < Player.transform.position.x ? "left" : "right";
        private float Ahead(Spot s) => s.At.z - Player.transform.position.z;
        private Spot Near()
        {
            Spot best = null; float d = Reach;
            foreach (var s in _spots) { if (s.G == null) continue; var v = s.At - Player.transform.position; v.y = 0f; float m = v.magnitude + (s.Read ? 4f : 0f); if (m < d) { d = m; best = s; } }
            return best;
        }
        private void Find()
        {
            _spots.Clear();
            foreach (var p in Object.FindObjectsOfType<Stage1Paper>()) _spots.Add(new Spot { G = p.gameObject, At = p.transform.position });
            foreach (var p in Object.FindObjectsOfType<Stage1WallGraph>()) _spots.Add(new Spot { G = p.gameObject, At = p.transform.position, Photo = true });
            _spots.Sort((a, b) => a.At.z.CompareTo(b.At.z));
        }
        public override string Status()
        {
            if (S.isShowingWallGraph) return (Shown(S.wallGraphUI) ? "A picture" : "A note") + " is open. Enter puts it away.";
            int left = 0; Spot next = null; foreach (var s in _spots) if (!s.Read) { left++; if (next == null && Ahead(s) > -Reach) next = s; }
            if (_spots.Count == 0) return base.Status();
            return base.Status() + " " + (left == 0 ? "You've read everything here." : left + " of " + _spots.Count + " not read yet." + (next == null ? " They're behind you." : Ahead(next) < 4f ? " One is beside you, on the " + Side(next) + "." : " The next one is " + Mathf.RoundToInt(Ahead(next) / 0.8f) + " steps ahead, on the " + Side(next) + "."));
        }
        public override void Tick()
        {
            if (S.step != _step) { _step = S.step; _spots.Clear(); _find = Time.time + 0.4f; }
            if (_find > 0f && Time.time > _find) { _find = 0f; Find(); if (_spots.Count > 0) { string w = _spots[0].Photo ? "picture" : "note"; Tell.Queue(_spots.Count == 1 ? "One " + w + " hangs on the wall." : _spots.Count + " " + w + "s hang on the walls."); } }
            base.Tick();
            var near = Near();
            foreach (var s in _spots)
            {
                if (s.Read || s.G == null) continue; float a = Ahead(s); if (a < -Reach || a > 14f) continue;
                s.Ping -= Time.deltaTime; if (s.Ping > 0f || S.isShowingWallGraph) continue;
                s.Ping = Mathf.Lerp(0.35f, 1.1f, Mathf.Abs(a) / 14f); Sounds.Play(Sounds.High, Side(s) == "left" ? -0.8f : 0.8f, s.Photo ? 1.3f : 1f, Mathf.Lerp(0.6f, 0.15f, Mathf.Abs(a) / 14f));
            }
            if (near != null && !near.Said && !near.Read) { near.Said = true; Tell.Queue((near.Photo ? "A picture" : "A note") + " on the " + Side(near) + ". Press Enter to look at it."); }
            // A click of the mouse, or the game's own keys, can open and close a note as well.
            bool showing = S.isShowingWallGraph;
            if (showing && !_open)
            {
                _open = true;
                if (Shown(S.wallGraphUI)) { if (near != null && near.Photo) near.Read = true; Tell.Queue("A picture is open. " + Open() + " Enter puts it away."); }
                else
                {
                    string t = Ui.TextOf(S.paperGraphUI); Story.Last = t; foreach (var x in _spots) if (!x.Photo && Text(x) == t) x.Read = true;
                    Tell.Queue("A note is open. " + (Voiced ? "" : Tell.Stop(t) + " ") + "Enter puts it away.");
                }
            }
            else if (_open && !showing) { _open = false; Tell.Queue("Put away."); }
        }
        protected override bool Paused => S.isShowingWallGraph || _find > 0f;
        protected override bool Halt()
        {
            if (S.isShowingWallGraph) return false;
            Spot here = null; foreach (var s in _spots) if (!s.Read && !s.Stopped && s.G != null && Ahead(s) < 3f && Ahead(s) > -Reach) { here = s; break; }
            if (here == null) return false; here.Stopped = true;
            if (here.Said) Tell.Queue((here.Photo ? "The picture" : "The note") + " is beside you, on the " + Side(here) + "."); return true;
        }
        public override bool Keys()
        {
            var s = S;
            if (In.Enter)
            {
                if (s.isShowingWallGraph) { s.HideWallGraph(); _open = false; Tell.Now("Put away."); return true; }
                var n = Near(); if (n == null) { Tell.Now("Nothing within reach. " + Status()); return true; }
                // Look straight at it, so the game itself finds it, then look ahead again.
                var pl = Player.transform.localPosition; pl.y = -540.384f; Player.transform.localPosition = pl; // between frames the walker sinks
                var c = s.playerCamera.transform; var was = c.rotation; c.LookAt(n.At); Physics.SyncTransforms(); s.Pressed(); c.rotation = was;
                if (!s.isShowingWallGraph) { Tell.Now("Step a little closer."); return true; }
                n.Read = true; _open = true; Say(n); return true;
            }
            if (In.Letter(KeyCode.N))
            {
                var l = new List<string>(); foreach (var x in _spots) if (x.Read && !x.Photo) l.Add(Text(x)); Tell.Now(l.Count > 0 ? string.Join(" ", l) : "You haven't read any notes here yet."); return true;
            }
            return base.Keys();
        }
        private static string Text(Spot n) { var p = n.G.GetComponent<Stage1Paper>(); return p != null ? Ui.Loc(p.content, "") : ""; }
        private static string Open()
        {
            var im = S.wallGraphUI.transform.Find("Image"); var sp = im != null ? im.GetComponent<UnityEngine.UI.Image>().sprite : null; string d = sp != null ? Pictures.Of(sp.name) : "";
            return d.Length > 0 ? d : "A photo.";
        }
        // The actor reads this note, and the player can hear them.
        private static bool Voiced { get { var ui = S.paperGraphUI.GetComponent<PaperGraphUI>(); return ui != null && (int)ui.v != 0 && (int)ui.v < AudioManager.instance.voList.Count && Story.ActorHeard && !Settings.ReadVoiced.On; } }
        private void Say(Spot n)
        {
            if (n.Photo) { Tell.Now(Open()); return; }
            string t = Text(n); Story.Last = t;
            if (!Voiced) Tell.Now(t); else Plugin.Log.LogInfo("VOICED: " + t);
        }
    }
}
