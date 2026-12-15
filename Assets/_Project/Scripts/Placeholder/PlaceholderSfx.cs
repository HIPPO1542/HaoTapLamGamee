using System;
using MaPhap.Skills;

namespace MaPhap.Placeholder
{
    /// <summary>ÂM THANH TẠM tự tổng hợp bằng code (không lấy từ game nào). Thay = ghi đè file WAV cùng tên.</summary>
    public static class PlaceholderSfx
    {
        public const int SampleRate = 22050;

        public static byte[] Wav(Sfx sound)
        {
            float[] b = Render(sound);
            var bytes = new byte[44 + b.Length * 2];
            void Text(int at, string s) { for (int i = 0; i < s.Length; i++) bytes[at + i] = (byte)s[i]; }
            void Int(int at, int v, int n) { for (int i = 0; i < n; i++) bytes[at + i] = (byte)(v >> (8 * i)); }
            Text(0, "RIFF"); Int(4, 36 + b.Length * 2, 4); Text(8, "WAVEfmt "); Int(16, 16, 4); Int(20, 1, 2); Int(22, 1, 2);
            Int(24, SampleRate, 4); Int(28, SampleRate * 2, 4); Int(32, 2, 2); Int(34, 16, 2); Text(36, "data"); Int(40, b.Length * 2, 4);
            for (int i = 0; i < b.Length; i++) Int(44 + i * 2, (short)(b[i] * 32000f), 2);
            return bytes;
        }

        public static float[] Render(Sfx sound)
        {
            var rng = new Random(1 + (int)sound);
            var b = new float[SampleRate]; // tối đa 1 giây, cắt phần im lặng ở cuối
            void Tone(float at, float dur, float f0, float f1, float vol, float square = 0f)
            {
                double phase = 0;
                int start = (int)(at * SampleRate), n = (int)(dur * SampleRate);
                for (int i = 0; i < n && start + i < b.Length; i++)
                {
                    float t = i / (float)n;
                    phase += f0 * Math.Pow(f1 / f0, t) / SampleRate;
                    float s = (float)Math.Sin(phase * Math.PI * 2);
                    s = s * (1f - square) + Math.Sign(s) * 0.6f * square;
                    b[start + i] += s * vol * Math.Min(1f, i / 60f) * (1f - t) * (1f - t);
                }
            }
            void Noise(float at, float dur, float cut0, float cut1, float vol, float attack = 0.02f)
            {
                float low = 0f;
                int start = (int)(at * SampleRate), n = (int)(dur * SampleRate);
                for (int i = 0; i < n && start + i < b.Length; i++)
                {
                    float t = i / (float)n;
                    float a = 1f - (float)Math.Exp(-2 * Math.PI * (cut0 + (cut1 - cut0) * t) / SampleRate);
                    low += a * ((float)rng.NextDouble() * 2f - 1f - low);
                    float env = t < attack ? t / attack : (1f - t) / (1f - attack);
                    b[start + i] += low * vol * env * env * 1.6f;
                }
            }
            switch (sound)
            {
                case Sfx.Swing: Noise(0, 0.12f, 700, 2600, 0.7f, 0.5f); break;
                case Sfx.Kick: Noise(0, 0.16f, 450, 1900, 0.9f, 0.5f); break;
                case Sfx.HitLight: Noise(0, 0.05f, 4500, 900, 0.8f); Tone(0, 0.1f, 190, 60, 1f); break;
                case Sfx.HitHeavy: Noise(0, 0.13f, 5500, 400, 1f); Tone(0, 0.24f, 150, 38, 1.2f); Tone(0, 0.04f, 420, 160, 0.6f, 0.5f); break;
                case Sfx.Dash: Noise(0, 0.26f, 700, 5000, 0.9f, 0.35f); break;
                case Sfx.Slash: Noise(0, 0.16f, 9000, 2500, 0.7f, 0.1f); Tone(0.01f, 0.3f, 2500, 2100, 0.3f); Tone(0.01f, 0.24f, 3770, 3300, 0.2f); break;
                case Sfx.ShieldUp: Tone(0, 0.36f, 220, 440, 0.7f); Tone(0.05f, 0.36f, 330, 660, 0.5f); Noise(0, 0.3f, 350, 150, 1f); break;
                case Sfx.ShieldBlock: Tone(0, 0.14f, 880, 640, 0.6f, 0.2f); Tone(0, 0.1f, 1330, 1100, 0.3f); Noise(0, 0.05f, 3000, 800, 0.7f); break;
                case Sfx.ShieldBreak: Noise(0, 0.32f, 6500, 500, 1f); Tone(0, 0.26f, 900, 180, 0.5f, 0.3f); Noise(0.08f, 0.2f, 5000, 900, 0.6f); break;
                case Sfx.Hurt: Tone(0, 0.16f, 300, 110, 0.6f, 0.4f); Noise(0, 0.06f, 2000, 500, 0.6f); break;
                case Sfx.CastKim: Tone(0, 0.2f, 1100, 2300, 0.4f); Tone(0.03f, 0.3f, 1760, 1740, 0.3f); Noise(0, 0.1f, 6000, 3000, 0.3f); break;
                case Sfx.CastMoc: Tone(0, 0.12f, 420, 880, 0.6f); Tone(0.06f, 0.14f, 520, 1040, 0.4f); Noise(0, 0.22f, 1500, 2600, 0.5f, 0.3f); break;
                case Sfx.CastThuy:
                    for (int i = 0; i < 4; i++) Tone(i * 0.055f, 0.1f, 300 + i * 70, 850 + i * 120, 0.5f);
                    Noise(0, 0.3f, 900, 400, 0.5f, 0.3f);
                    break;
                case Sfx.CastHoa: Noise(0, 0.42f, 500, 2600, 1f, 0.2f); Tone(0, 0.3f, 140, 60, 0.7f); break;
                case Sfx.CastTho: Tone(0, 0.42f, 95, 34, 1.2f); Noise(0, 0.38f, 700, 150, 1.2f); break;
                case Sfx.Zap: Tone(0, 0.22f, 1700, 90, 0.5f, 1f); Noise(0, 0.24f, 9000, 3000, 0.6f); Noise(0.1f, 0.14f, 9000, 5000, 0.5f); break;
                case Sfx.Wind: Noise(0, 0.6f, 400, 2400, 1f, 0.5f); break;
                case Sfx.Dark: Tone(0, 0.5f, 200, 70, 0.6f, 0.5f); Tone(0, 0.5f, 211, 75, 0.6f, 0.5f); break;
                case Sfx.Summon: Tone(0, 0.25f, 440, 440, 0.5f); Tone(0.09f, 0.25f, 554, 554, 0.5f); Tone(0.18f, 0.35f, 659, 659, 0.5f); break;
                default: Tone(0, 0.85f, 110, 220, 0.7f); Tone(0.05f, 0.8f, 165, 330, 0.5f); Noise(0, 0.7f, 300, 1500, 0.8f, 0.5f); break;
            }
            float peak = 0.01f;
            int end = 1;
            for (int i = 0; i < b.Length; i++)
            {
                peak = Math.Max(peak, Math.Abs(b[i]));
                if (Math.Abs(b[i]) > 0.0005f) end = i + 1;
            }
            var cut = new float[end];
            for (int i = 0; i < end; i++) cut[i] = b[i] / peak * 0.9f;
            return cut;
        }
    }
}
