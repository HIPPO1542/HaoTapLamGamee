using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Hình của chiêu theo 7 cấp: mỗi cấp to và dày hơn một chút, cấp 3, 5, 7 đổi hẳn vẻ ngoài.
    /// Cấp 3 mở nét phụ riêng từng chiêu, cấp 5 có đạn mới và linh thể của hệ, cấp 7 linh thể cỡ lớn.
    /// Chỉ là hình: tầm và sát thương ở <see cref="SkillLevelRules"/>.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class SkillLook
    {
        private static Material _ink;

        // Ô 1–4 dùng chung một vật liệu, giảm độ bão hòa nhưng giữ độ sáng của lõi.
        internal static void Tone(SpriteRenderer renderer)
        {
            if (!_ink)
            {
                var shader = Resources.Load<Shader>("SkillInk");
                if (!shader) return;
                _ink = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }
            renderer.sharedMaterial = _ink;
        }

        // Một dấu cho mỗi lần tung chiêu, không nhân theo số mục tiêu hay nhịp sát thương.
        internal static void Rank(int slot, int level, Vector2 at, Color tint, bool light, Vector2 axis = default)
        {
            int tier = Tier(level);
            if (tier == 0) return;
            var frames = Placeholder.SkillRankArt.Frames(slot, tier);
            float size = slot switch { 1 => .54f, 3 => .95f, 4 => 1.16f, 5 => 1.08f, 6 => 1.18f, 7 => 1.15f, 8 => 1.04f, _ => 1f };
            float duration = slot switch { 1 => .085f, 3 => .19f, 8 => .52f, 5 => .42f, _ => .32f };
            var mark = FrameFx.Burst("Skill_Rank", frames, null, Color.white, at,
                size * (light ? .82f : 1f), 22, frames.Length/duration);
            var image = mark.GetComponent<SpriteRenderer>();
            var color = RankColor(tint, light);
            if (slot == 1) color.a *= .6f;
            image.color = color;
            if (axis.sqrMagnitude > .001f)
                mark.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(axis.y, axis.x)*Mathf.Rad2Deg);
        }

        internal static Color RankColor(Color tint, bool light)
        {
            Color color = Color.Lerp(tint, Color.white, .37f);
            color.a = light ? .55f : .93f;
            return color;
        }

        internal static float Compact(int level) => 0.92f + 0.022f * SkillLevelRules.Clamp(level);

        internal static GameObject Snap(string name, Sprite[] frames, Sprite fallback, Color color,
            Vector2 at, float scale, int order, int level, float seconds=0.16f)
        {
            var burst = FrameFx.Burst(name, frames, fallback, color, at, scale * Compact(level), order,
                frames is { Length: > 0 } ? frames.Length / seconds : 32f);
            if (burst) Tone(burst.GetComponent<SpriteRenderer>());
            return burst;
        }

        internal static void Contact(ElementDefinition element, Vector2 at, float scale, int level)
        {
            // Narrow flash on metal, more vertical space for vines and spray, low dust on stone.
            Vector2 shape = element.Type switch
            {
                ElementType.Kim => new Vector2(0.9f,1.12f),
                ElementType.Moc => new Vector2(0.86f,1.14f),
                ElementType.Thuy => new Vector2(1.08f,0.96f),
                ElementType.Hoa => new Vector2(0.97f,1.09f),
                _ => new Vector2(1.08f,0.84f)
            };
            var flash=Snap("Skill_Impact",element.HitFrames,element.StrikeSprite,Color.white,
                at,scale*0.65f,21,level,element.Type==ElementType.Kim ? 0.13f : 0.16f);
            if(!flash) return;
            flash.transform.localScale=Vector3.Scale(flash.transform.localScale,new Vector3(shape.x,shape.y,1));
        }

        // Chỉ số [cấp - 1]
        private static readonly float[] Sizes = { 1.00f, 1.04f, 1.08f, 1.12f, 1.16f, 1.20f, 1.24f };
        private static readonly int[] MoteCounts = { 0, 2, 3, 4, 5, 6, 8 };
        private static readonly float[] SpiritSizes = { 0f, 0f, 0f, 0f, 0.58f, 0.68f, 0.82f };

        /// <summary>Bậc hình: 0 = cấp 1–2, 1 = cấp 3–4, 2 = cấp 5–6, 3 = cấp 7.</summary>
        public static int Tier(int level) => (SkillLevelRules.Clamp(level) - 1) / 2;

        /// <summary>Cỡ hiệu ứng so với cấp 1.</summary>
        public static float Size(int level) => Sizes[SkillLevelRules.Clamp(level) - 1];

        /// <summary>Số mảnh năng lượng văng thêm.</summary>
        public static int Motes(int level) => MoteCounts[SkillLevelRules.Clamp(level) - 1];

        /// <summary>Cỡ linh thể, 0 = chưa có.</summary>
        public static float SpiritSize(int level) => SpiritSizes[SkillLevelRules.Clamp(level) - 1];

        /// <summary>Đạn ô 2 theo cấp: từ cấp 5 dùng hình mới.</summary>
        public static Sprite[] Shot(ElementDefinition element, int level) =>
            Tier(level) >= 2 && element.AwakenShot.Length > 0 ? element.AwakenShot : element.ShotFrames;

        /// <summary>Hình đạn cấp cao vẽ to hơn (nhiều nét hơn): đưa về gần cỡ đạn thường rồi mới nhân cấp.</summary>
        public static float ShotFit(Sprite[] frames) => frames.Length == 0 || frames[0] == null ? 1f : Mathf.Min(1f, 1.75f / Mathf.Max(0.1f, frames[0].bounds.size.x));

        /// <summary>Linh thể của hệ trồi lên từ mặt đất, đứng sau người và quái để không che trận đánh.</summary>
        public static StagedFx Spirit(Sprite[] frames, Vector2 near, int level, bool flip, float hold = 0.55f, float scale = 1f, Transform parent = null)
        {
            float size = SpiritSize(level) * scale;
            if (size <= 0f || frames == null || frames.Length < 4) return null;
            StagedFx fx = StagedFx.Spawn("Skill_Spirit", frames, SkillGround.Below(near), size, 3, 13f, 2, 3, hold, 0f, flip, parent);
            return fx != null ? fx.Sustain(0.72f) : null;
        }

        /// <summary>Giữ một chớp chính trên mỗi mục tiêu.</summary>
        public static void Impact(string name, Sprite[] frames, Sprite fallback, Color color, Vector2 at, float scale, int order, int level, Sprite mote = null, bool reduced = false)
        {
            float size = scale * Size(level);
            FrameFx.Burst(name, frames, fallback, color, at, size, order);
            if (scale < 0.6f) return; // nhịp sát thương nhỏ: chỉ to thêm, khỏi rối mắt
            Scatter(mote, at, reduced ? 0 : Mathf.Min(2, Motes(level)), Size(level));
        }

        /// <summary>Mảnh năng lượng văng chếch lên rồi tắt.</summary>
        public static void Scatter(Sprite sprite, Vector2 at, int count, float size)
        {
            if (sprite == null) return;
            float width = Mathf.Max(0.1f, sprite.bounds.size.x);
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.Lerp(15f, 165f, (i + 0.5f) / count) + (i % 2 == 0 ? 6f : -6f);
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * Vector2.right;
                SpriteRenderer piece = FadeOut.Spawn("Skill_Mote", sprite, at + direction * 0.25f, Color.white, 0.3f + (i % 3) * 0.06f, 17);
                piece.transform.rotation = Quaternion.Euler(0f, 0f, angle);
                piece.transform.localScale = Vector3.one * ((i % 2 == 0 ? 0.36f : 0.26f) * size / width);
                Drift.Set(piece, direction * (i % 2 == 0 ? 5.2f : 3.6f));
            }
        }
    }
}
