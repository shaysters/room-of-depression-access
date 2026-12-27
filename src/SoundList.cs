using System;
using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The sound glossary in the mod's settings: every sound the mod makes, played the way it comes in the game, and what it means.
    internal sealed class SoundList : Place
    {
        private sealed class Note { public float At, Pan, Pitch, Vol; public Func<AudioClip> Clip; }
        private sealed class Entry { public string Name, Means; public Note[] Play; }

        private static Note T(float at, float pan = 0f, float pitch = 1f, float vol = 0.5f) => new Note { At = at, Pan = pan, Pitch = pitch, Vol = vol, Clip = () => Sounds.Tick_ };
        private static Note H(float at, float pan = 0f, float pitch = 1f, float vol = 0.5f) => new Note { At = at, Pan = pan, Pitch = pitch, Vol = vol, Clip = () => Sounds.High };
        private static Note L(float at, float pan = 0f, float pitch = 1f, float vol = 0.5f) => new Note { At = at, Pan = pan, Pitch = pitch, Vol = vol, Clip = () => Sounds.Low };
        private static Note One(Func<AudioClip> c) => new Note { Pitch = 1f, Vol = 0.6f, Clip = c };
        private static Entry E(string name, string means, params Note[] play) => new Entry { Name = name, Means = means, Play = play };

        private static readonly Entry[] All =
        {
            E("Three rising notes", "That's right, or it's done.", One(() => Sounds.Good)),
            E("Two falling notes", "Something went wrong: a wrong number, or a thought gets in the way.", One(() => Sounds.Bad)),
            E("Dull thud", "That doesn't work: it doesn't fit, there's no way on, or it's the wrong moment.", One(() => Sounds.Bump)),
            E("High tone", "The story waits for you. Press Enter to go on.", H(0f)),
            E("Clicks that climb", "You're getting closer: in tunnels to the light, in some chapters to the right place or to the end of what you're doing.", T(0f, 0f, 0.7f, 0.6f), T(0.3f, 0f, 0.9f, 0.6f), T(0.6f, 0f, 1.1f, 0.6f), T(0.9f, 0f, 1.3f, 0.6f), T(1.2f, 0f, 1.5f, 0.6f)),
            E("Tunnels, repeated high tone from the left or right", "A note you haven't read hangs on that side. It gets louder and faster as you come closer.", H(0f, -0.8f, 1f, 0.2f), H(0.9f, -0.8f, 1f, 0.35f), H(1.5f, -0.8f, 1f, 0.5f), H(1.9f, -0.8f, 1f, 0.6f)),
            E("Tunnels, the same tone, but higher", "A picture hangs on that side.", H(0f, 0.8f, 1.3f, 0.2f), H(0.9f, 0.8f, 1.3f, 0.35f), H(1.5f, 0.8f, 1.3f, 0.5f), H(1.9f, 0.8f, 1.3f, 0.6f)),
            E("Phone, short high tone", "A new message. In the middle, it's in the chat you have open. From the right, it's in another chat.", H(0f, 0f, 1.2f), H(0.7f, 0.6f, 1.2f)),
            E("Carrying something or aiming the camera, clicks from the left or right", "The right place is on that side.", T(0f, -1f), T(0.22f, -1f), T(0.44f, -1f), T(1f, 1f), T(1.22f, 1f), T(1.44f, 1f)),
            E("Carrying or aiming, higher or lower clicks", "Higher: the right place is above. Lower: it's below.", T(0f, 0f, 1.3f), T(0.22f, 0f, 1.3f), T(0.44f, 0f, 1.3f), T(1f, 0f, 0.75f), T(1.22f, 0f, 0.75f), T(1.44f, 0f, 0.75f)),
            E("Carrying or aiming, high tone in the middle", "You're over the right place. Press Enter.", H(0f, 0f, 1.2f), H(0.22f, 0f, 1.2f)),
            E("Chapters 3 and 18, low tones here and there", "Another thought drifts over the number pad.", L(0f, -0.6f, 0.9f, 0.35f), L(0.5f, 0.4f, 1.15f, 0.35f)),
            E("Chapter 7, low tone from one side", "A thought is there.", L(0f, -0.7f, 1f, 0.6f)),
            E("Chapter 7, high tone", "The thought is rubbed away.", H(0f, 0f, 1f, 0.6f)),
            E("Chapter 8, high tone from the right", "The others make a face. Hold the same one.", H(0f, 0.5f)),
            E("Chapter 8, one click", "That isn't the face the others make.", T(0f)),
            E("Chapter 9, slow, even clicks", "The day scrolls by.", T(0f, 0f, 1f, 0.35f), T(0.35f, 0f, 1f, 0.35f), T(0.7f, 0f, 1f, 0.35f), T(1.05f, 0f, 1f, 0.35f)),
            E("Chapter 10, clicks from one side, then a high tone", "The clicks come from the side the cutting line is on, and get higher as the knife comes closer. At the high tone it's over the line.", T(0f, 1f, 0.8f, 0.6f), T(0.18f, 0.8f, 0.95f, 0.6f), T(0.36f, 0.4f, 1.1f, 0.6f), H(0.54f, 0f, 1.3f, 0.6f)),
            E("Chapter 10, soft low clicks", "They tell you which side the spatula is on.", L(0f, -0.7f, 1f, 0.25f), L(0.3f, 0f, 1f, 0.25f), L(0.6f, 0.7f, 1f, 0.25f)),
            E("Chapter 15, one click", "A piece slid, but it isn't in its right place yet.", T(0f)),
            E("Chapter 19, soft click from one side", "A sound of the night is on its way.", T(0f, -0.6f, 1f, 0.4f)),
            E("Chapter 19, high tone from one side", "The sound has arrived. Press Enter now.", H(0f, -0.6f, 1f, 0.6f)),
        };

        private static bool _open; internal static bool IsOpen => _open;
        private static Entry _now; private static float _start; private static int _next; private int _heard = -1;
        internal static void Open() { _open = true; }
        internal static void Shut() { _open = false; _now = null; }

        public override bool Active() => _open;
        public override string Title => "Sound glossary, " + All.Length + " sounds";
        public override string Help => "Up and down: go through the sounds. You hear each one and what it means.\nEnter: play the sound again.\nEscape: back to the mod settings.";
        public override void Enter() { _heard = -1; }
        public override void Leave() { _now = null; }
        public override void Tick()
        {
            if (Nav.Index != _heard) Start(Nav.Index);
            while (_now != null && _next < _now.Play.Length && Time.unscaledTime - _start >= _now.Play[_next].At) { var n = _now.Play[_next++]; Sounds.Play(n.Clip(), n.Pan, n.Pitch, n.Vol); }
        }
        private void Start(int i) { _heard = i; _now = All[Mathf.Clamp(i, 0, All.Length - 1)]; _start = Time.unscaledTime; _next = 0; }
        public override List<Item> Items()
        {
            var l = new List<Item>();
            for (int i = 0; i < All.Length; i++) { int n = i; l.Add(new Item(All[n].Name + ". " + All[n].Means, () => Start(n))); }
            return l;
        }
        public override void Back() { Shut(); ModSettings.AtSounds = true; }
    }
}
