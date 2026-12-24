using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Lấy mẫu hai phía từ chân người vận một lần khi mở lĩnh vực.</summary>
    internal sealed class DomainContour
    {
        // 64 đoạn, trùng với số khoảng nội suy trong SkillInk.
        private const int Half = 32;
        private readonly float[] _y = new float[2 * Half + 1];
        private float _step, _x;
        private bool _grounded;
        private float _bottom;
        private int _left = Half, _right = Half;

        internal DomainContour(Vector2 center, float radius)
        {
            Sample(center, radius);
        }

        internal void Sample(Vector2 center, float radius)
        {
            _left = _right = Half;
            _x = center.x;
            _step = Mathf.Max(0.001f, radius / Half);
            bool found = SkillGround.TryBelow(center, out var foot);
            _bottom = _y[Half] = foot.y;
            _grounded = found && center.y - foot.y <= 1.35f;
            for (int side = -1; side <= 1; side += 2)
            {
                float last = foot.y;
                bool connected = found;
                for (int n = 1; n <= Half; n++)
                {
                    int i = Half + side * n;
                    float x = _x + side * n * _step;
                    // Đi theo từng đoạn dốc. Không dò xuyên sang tầng dưới hay bắt vào mái phía trên.
                    if (connected && SkillGround.TryBelow(new Vector2(x, last + _step), out var p) &&
                        Mathf.Abs(p.y - last) <= _step + 0.08f)
                    {
                        last = p.y;
                        if (side < 0) _left = i;
                        else _right = i;
                    }
                    else connected = false;
                    _y[i] = last;
                    _bottom = Mathf.Min(_bottom, last);
                }
            }
        }

        private float Height(float index)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(index), 0, 2 * Half - 1);
            return Mathf.Lerp(_y[i], _y[i + 1], index - i);
        }

        internal Vector2 At(float offset) => new Vector2(_x + offset, Height(Half + offset / _step));

        // Chỉ bù phần sát mặt dốc bị hụt ở rìa đường tròn.
        internal bool OnSlope(Vector2 point)
        {
            float index = Half + (point.x - _x) / _step;
            if (!_grounded || index < _left || index > _right) return false;
            float ground = Height(index);
            float above = point.y - ground;
            return Mathf.Abs(ground - _y[Half]) > 0.05f && above >= 0 && above <= 1.5f;
        }

        internal void Fit(SpriteRenderer core, ref Material mat)
        {
            float depth = _y[Half] - _bottom;
            if (depth < 0.04f) return;
            var shader = Resources.Load<Shader>("SkillInk");
            if (!shader) return;
            float height = core.sprite.bounds.size.y;
            var offsets = UnityEngine.Pool.ListPool<float>.Get();
            for (int i = 0; i < _y.Length; i++)
                offsets.Add(Mathf.Min(0, (_y[i] - _y[Half]) / height));
            if (!mat) mat = new Material(shader);
            mat.EnableKeyword("DOMAIN_SLOPE");
            mat.SetFloat("_Depth", depth);
            mat.SetFloat("_Stretch", depth / height);
            mat.SetFloatArray("_Floor", offsets);
            core.sharedMaterial = mat;
            UnityEngine.Pool.ListPool<float>.Release(offsets);
        }
    }
}
