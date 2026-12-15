using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Trôi đều theo một hướng, dùng cho mảnh hiệu ứng nhỏ.</summary>
    public class Drift : MonoBehaviour
    {
        public Vector2 Velocity { get; set; }

        private void Update() => transform.position += (Vector3)(Velocity * Time.deltaTime);
    }
}
