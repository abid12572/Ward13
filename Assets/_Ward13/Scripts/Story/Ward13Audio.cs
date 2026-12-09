using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// The story's three small sounds, generated from maths: the elevator ding, the night-time electrical hum and
    /// the Patient 27 whisper. The setup tool saves them as WAV files in Assets/_Ward13/Audio/Story and puts them on
    /// AudioSources in the scene; these generators are only the fallback if a source has no clip.
    /// </summary>
    public static class Ward13Audio
    {
        public const int Rate = 44100;
        static AudioClip ding, hum, whisper;

        public static AudioClip Ding => ding ? ding : ding = Clip("W13_Ding", DingSamples());
        public static AudioClip Hum => hum ? hum : hum = Clip("W13_Hum", HumSamples());
        public static AudioClip Whisper => whisper ? whisper : whisper = Clip("W13_Whisper", WhisperSamples());

        public static float[] DingSamples()
        {
            var d = new float[(int)(Rate * 2.2f)];
            AddBell(d, 0f, 1318.5f, 0.35f);       // high tone
            AddBell(d, 0.55f, 1046.5f, 0.35f);    // then lower, like a hospital lift
            return d;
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

        public static float[] HumSamples()
        {
            var d = new float[Rate * 2];    // 2 s = whole number of 50 Hz cycles, so it loops without a click
            var rng = new System.Random(13);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                d[i] = 0.18f * Mathf.Sin(2 * Mathf.PI * 50f * t) + 0.08f * Mathf.Sin(2 * Mathf.PI * 100f * t)
                     + 0.03f * Mathf.Sin(2 * Mathf.PI * 150f * t) + 0.01f * (float)(rng.NextDouble() * 2 - 1);
            }
            return d;
        }

        public static float[] WhisperSamples()
        {
            var d = new float[(int)(Rate * 1.4f)];
            var rng = new System.Random(27);
            float lp = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.4f)) * (0.6f + 0.4f * Mathf.Sin(2 * Mathf.PI * 6f * t));
                lp += 0.25f * ((float)(rng.NextDouble() * 2 - 1) - lp);
                d[i] = 0.5f * env * lp;
            }
            return d;
        }

        static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create(name, data.Length, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }
    }
}
