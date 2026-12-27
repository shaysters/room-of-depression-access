using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // The mod's few short sounds, made here from plain tones (no sound files).
    internal static class Sounds
    {
        private const int Rate = 44100;
        private static GameObject _go; private static AudioSource[] _v; private static int _n;
        public static AudioClip Tick_, Low, High, Good, Bad, Bump;
        public static int Played; public static string LastClip = ""; public static float LastPan, LastPitch;

        public static void Tick()
        {
            if (_go != null && Tick_ != null && Tick_.samples > 0) return;
            // Other headphones or speakers: Unity starts its sound anew, and sounds that were made here, not loaded from a file, are empty from then on.
            if (_go != null) UnityEngine.Object.Destroy(_go);
            foreach (var c in new[] { Tick_, Low, High, Good, Bad, Bump }) if (c != null) UnityEngine.Object.Destroy(c);
            _go = new GameObject("RoDAccess sounds") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(_go);
            _v = new AudioSource[6];
            for (int i = 0; i < 6; i++) { _v[i] = _go.AddComponent<AudioSource>(); _v[i].playOnAwake = false; _v[i].spatialBlend = 0f; _v[i].ignoreListenerPause = true; }
            Tick_ = Tone("tick", 0.07f, t => S(t, 1320) + 0.4f * S(t, 2640));
            Low = Tone("low", 0.11f, t => S(t, 440));
            High = Tone("high", 0.09f, t => S(t, 880) + 0.3f * S(t, 1760));
            Good = Tone("good", 0.3f, t => t < 0.1f ? S(t, 784) : t < 0.2f ? S(t, 988) : S(t, 1175));
            Bad = Tone("bad", 0.25f, t => t < 0.12f ? S(t, 330) : S(t, 247));
            Bump = Tone("bump", 0.12f, t => S(t, 95) + 0.6f * S(t, 63));
        }
        private static float S(float t, float hz) => Mathf.Sin(2f * Mathf.PI * hz * t);
        private static AudioClip Tone(string name, float sec, Func<float, float> wave)
        {
            int n = (int)(sec * Rate); var d = new Il2CppStructArray<float>(n);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate, edge = Mathf.Min(1f, Mathf.Min(t / 0.004f, (sec - t) / 0.02f));
                d[i] = wave(t) * edge * Mathf.Exp(-4f * t / sec) * 0.5f;
            }
            var c = AudioClip.Create("access-" + name, n, 1, Rate, false);
            c.SetData(d, 0); c.hideFlags = HideFlags.HideAndDontSave;
            return c;
        }
        public static void Play(AudioClip c, float pan = 0f, float pitch = 1f, float vol = 1f)
        {
            if (_v == null || c == null) return;
            Played++; LastPan = pan; LastPitch = pitch; LastClip = c == High ? "High" : c.name;
            var a = _v[_n = (_n + 1) % _v.Length];
            a.clip = c; a.panStereo = Mathf.Clamp(pan, -1f, 1f); a.pitch = pitch;
            a.volume = vol * (Settings.Volume.Index == 0 ? 0.25f : Settings.Volume.Index == 1 ? 0.5f : 0.9f);
            a.Play();
        }
    }
}
