using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Mỗi người dùng lại tối đa 12 tia. Các tia giữ tọa độ thế giới khi người đánh di chuyển.</summary>
    [DisallowMultipleComponent]
    public class HitSpark : MonoBehaviour
    {
        private const int Capacity = 12;
        private const float Lifetime = 0.2f;
        private struct Particle
        {
            public SpriteRenderer View;
            public Vector2 Position, Speed;
            public float Remaining;
        }

        private readonly Particle[] _bits = new Particle[Capacity];
        private int _cursor;
        private Player.PlayerMotor2D _motor;
        private const int RemoteLimit = 8;
        private void Awake() => _motor = GetComponent<Player.PlayerMotor2D>();

        public void Emit(Sprite pixel, Vector2 at, float dir, Color color, int count, float speed, float size = 0.09f)
        {
            if (pixel == null || count <= 0) return;
            enabled = true;
            count = Mathf.Min(count, 5);
            bool reduced = _motor && _motor.ReduceParticles;
            if (reduced) count = _motor.LightFx ? 1 : (count + 1) / 2;
            int limit = reduced ? Mathf.Min(RemoteLimit, Capacity) : Capacity;
            if (_cursor >= limit) _cursor = 0;
            for (int i = 0; i < count; i++)
            {
                ref Particle bit = ref _bits[_cursor];
                _cursor = (_cursor + 1) % limit;
                if (bit.View == null)
                {
                    bit.View = new GameObject("Hit_Spark").AddComponent<SpriteRenderer>();
                    bit.View.transform.SetParent(transform, false);
                    bit.View.sortingOrder = 21;
                }
                float angle = dir == 0f ? i * 360f / count : -30f + (i + 0.5f) * 110f / count;
                bit.Position = at;
                bit.Speed = Quaternion.Euler(0, 0, angle) * Vector2.right * (speed * (i % 2 == 0 ? 0.85f : 0.55f));
                if (dir < 0) bit.Speed.x = -bit.Speed.x;
                bit.Remaining = Lifetime;
                bit.View.transform.position = at;
                bit.View.transform.localScale = new Vector3(size / pixel.bounds.size.x, size / pixel.bounds.size.y, 1);
                bit.View.sprite = pixel;
                bit.View.color = i % 2 == 0 ? color : Color.Lerp(color, Color.white, 0.65f);
                bit.View.enabled = true;
            }
        }

        private void LateUpdate()
        {
            bool alive = false;
            for (int i = 0; i < Capacity; i++)
            {
                ref Particle bit = ref _bits[i];
                if (bit.Remaining <= 0) continue;
                bit.Remaining -= Time.deltaTime;
                if (bit.Remaining <= 0)
                {
                    bit.View.enabled = false;
                    continue;
                }
                alive = true;
                bit.Speed.y -= 12f * Time.deltaTime;
                bit.Position += bit.Speed * Time.deltaTime;
                bit.View.transform.position = bit.Position;
                Color color = bit.View.color;
                color.a = Mathf.Min(1, 1.6f * bit.Remaining / Lifetime);
                bit.View.color = color;
            }
            enabled = alive;
        }
    }
}
