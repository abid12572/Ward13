using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Small sounds generated in code (no audio files needed): the elevator ding, the night-time electrical hum
    /// and a whisper for the Patient 27 glimpse. Replace with real clips later by assigning AudioClips instead.
    /// </summary>
    public static class Ward13Audio
    {
        const int Rate = 44100;
        static AudioClip ding, hum, whisper;

        public static AudioClip Ding => ding ? ding : ding = MakeDing();
        public static AudioClip Hum => hum ? hum : hum = MakeHum();
        public static AudioClip Whisper => whisper ? whisper : whisper = MakeWhisper();

        static AudioClip MakeDing()
        {
            int n = (int)(Rate * 2.2f);
            var d = new float[n];
            // Two soft bell tones, like a hospital lift: high then lower.
            AddBell(d, 0f, 1318.5f, 0.35f);
            AddBell(d, 0.55f, 1046.5f, 0.35f);
            return Clip("W13_Ding", d);
        }

        static void AddBell(float[] d, float start, float freq, float amp)
        {
            int s = (int)(start * Rate);
            for (int i = s; i < d.Length; i++)
            {
                float t = (i - s) / (float)Rate;
                float env = Mathf.Exp(-t * 2.6f) * Mathf.Clamp01(t * 200f);
                d[i] += amp * env * (Mathf.Sin(2 * Mathf.PI * freq * t) + 0.3f * Mathf.Sin(2 * Mathf.PI * freq * 2.76f * t));
            }
        }

        static AudioClip MakeHum()
        {
            int n = Rate * 2;   // 2 s = whole number of 50 Hz cycles, so it loops without a click
            var d = new float[n];
            var rng = new System.Random(13);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = 0.18f * Mathf.Sin(2 * Mathf.PI * 50f * t) + 0.08f * Mathf.Sin(2 * Mathf.PI * 100f * t)
                     + 0.03f * Mathf.Sin(2 * Mathf.PI * 150f * t) + 0.01f * (float)(rng.NextDouble() * 2 - 1);
            }
            return Clip("W13_Hum", d);
        }

        static AudioClip MakeWhisper()
        {
            int n = (int)(Rate * 1.4f);
            var d = new float[n];
            var rng = new System.Random(27);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.4f)) * (0.6f + 0.4f * Mathf.Sin(2 * Mathf.PI * 6f * t));
                lp += 0.25f * ((float)(rng.NextDouble() * 2 - 1) - lp);
                d[i] = 0.5f * env * lp;
            }
            return Clip("W13_Whisper", d);
        }

        static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create(name, data.Length, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }
    }
}
