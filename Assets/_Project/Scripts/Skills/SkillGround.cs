using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Tìm mặt đất hoặc mặt bục để chông, lửa, cây mọc đúng chỗ.</summary>
    public static class SkillGround
    {
        private const float MaxDrop = 8f;
        private static readonly RaycastHit2D[] Hits = new RaycastHit2D[16];

        /// <summary>Điểm trên mặt đất ngay dưới <paramref name="point"/>. Không có đất thì lấy ngang chân.</summary>
        public static Vector2 Below(Vector2 point)
        {
            TryBelow(point, out var found);
            return found;
        }

        internal static bool TryBelow(Vector2 point, out Vector2 found)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            int n = Physics2D.Raycast(point + new Vector2(0f, 0.1f), Vector2.down, filter, Hits, MaxDrop);
            float best = float.MaxValue;
            found = new Vector2(point.x, point.y - 0.75f);
            for (int i = 0; i < n; i++)
            {
                // Bỏ qua người và quái (có Rigidbody động), tường và trần.
                if (Hits[i].rigidbody != null && Hits[i].rigidbody.bodyType != RigidbodyType2D.Static) continue;
                if (Hits[i].normal.y < 0.5f || Hits[i].distance <= 0f || Hits[i].distance >= best) continue;
                best = Hits[i].distance;
                found = Hits[i].point;
            }
            return best < float.MaxValue;
        }
    }
}
