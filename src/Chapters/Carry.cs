using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Carrying a thing with the arrow keys by ear: clicks come from the side the goal is on, higher when it lies
    // above and lower when it lies below. Over the goal the thing rests until the arrow key is let go.
    internal sealed class Carry
    {
        public GameObject Thing; public string Goal = "the photo"; private RectTransform _r; private Vector2 _from, _min, _max; private bool _over, _stop; private float _beep;
        public bool On => Thing != null;
        public bool Over { get { var p = _r.anchoredPosition; return p.x >= _min.x && p.x <= _max.x && p.y >= _min.y && p.y <= _max.y; } }
        public void Take(GameObject g, Vector2 min, Vector2 max, string goal)
        {
            Thing = g; Goal = goal; _r = g.GetComponent<RectTransform>(); _from = _r.anchoredPosition; _min = min; _max = max; _over = _stop = false; _beep = 0f;
            Drag.Begin(g); Tell.Now("Picked up. Carry it to " + goal + ".");
        }
        public void Drop() { Thing = null; }
        public void PutBack() { _r.anchoredPosition = _from; var c = Thing.GetComponent<CanvasGroup>(); if (c != null) { c.alpha = 1f; c.blocksRaycasts = true; } Thing = null; }
        // Lets go. True if the thing was over its goal.
        public bool Release() { bool over = Over; var g = Thing; Drag.End(g); Thing = null; return over; }
        public void Home() { _r.anchoredPosition = _from; }
        public bool Move()
        {
            if (In.X == 0 && In.Y == 0) { _stop = false; return false; }
            if (_stop) return true;
            var p = _r.anchoredPosition + new Vector2(In.X, In.Y) * 520f * Time.deltaTime; var mid = (_min + _max) / 2f;
            p.x = Mathf.Clamp(p.x, Mathf.Min(_from.x, mid.x) - 500f, Mathf.Max(_from.x, mid.x) + 500f); p.y = Mathf.Clamp(p.y, Mathf.Min(_from.y, mid.y) - 400f, Mathf.Max(_from.y, mid.y) + 400f);
            _r.anchoredPosition = p; bool on = Over; _beep -= Time.deltaTime; var to = mid - p;
            if (on != _over) { _over = on; _stop = on; Tell.Now(on ? "Over " + Goal + "." : "Off " + Goal + "."); }
            if (_beep <= 0f) { _beep = 0.22f; Sounds.Play(on ? Sounds.High : Sounds.Tick_, on ? 0f : Mathf.Clamp(to.x / 300f, -1f, 1f), on ? 1.2f : to.y > 60f ? 1.3f : to.y < -60f ? 0.75f : 1f, 0.5f); }
            return true;
        }
    }
}
