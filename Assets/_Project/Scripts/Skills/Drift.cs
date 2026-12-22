using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Trôi đều theo một hướng, dùng cho mảnh hiệu ứng nhỏ.</summary>
    public class Drift : MonoBehaviour
    {
        public Vector2 Velocity { get; set; }

        internal static void Set(SpriteRenderer image, Vector2 velocity)
        {
            if (!image.TryGetComponent<Drift>(out var drift)) drift = image.gameObject.AddComponent<Drift>();
            drift.Velocity = velocity;
            drift.enabled = true;
        }

        private void Update() => transform.position += (Vector3)(Velocity * Time.deltaTime);
    }
}
