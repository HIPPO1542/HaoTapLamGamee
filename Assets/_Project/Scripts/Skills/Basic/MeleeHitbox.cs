using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Vùng đánh cận chiến: hình chữ nhật từ tâm nhân vật kéo ra phía trước.</summary>
    public static class MeleeHitbox
    {
        public static void Compute(Vector2 origin, bool facingRight, float range, float height,
            out Vector2 center, out Vector2 size)
        {
            float dir = facingRight ? 1f : -1f;
            center = origin + new Vector2(dir * range * 0.5f, 0f);
            size = new Vector2(range, height);
        }
    }
}
