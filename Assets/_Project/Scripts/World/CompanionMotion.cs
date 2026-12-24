using UnityEngine;

namespace MaPhap.World
{
    // Lưu tọa độ thế giới riêng để pet không bị kéo theo transform của chủ khi nhảy hoặc bay.
    internal sealed class CompanionMotion
    {
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[12];
        private ContactFilter2D _filter;
        private Vector2 _position;
        private float _stride, _fall, _clock, _scale, _flap, _rest, _lastOwnerX;
        private bool _placed;
        private Placeholder.TigerGait _tiger;
        private int _stage;
        private int _species;
        private Placeholder.DepthArt _art;
        private SpriteRenderer _shadow;

        internal void Dispose()
        {
            _art?.Dispose();
            _tiger?.Dispose();
        }

        private void Shadow(SpriteRenderer image, float floor)
        {
            if (!_shadow)
            {
                _art = new Placeholder.DepthArt();
                _shadow = new GameObject("Bóng linh thú").AddComponent<SpriteRenderer>();
                _shadow.transform.SetParent(image.transform, false);
                _shadow.sortingOrder = 4;
                _shadow.sprite = _art.Shadow;
            }
            _shadow.enabled = !float.IsNaN(floor) || Floor(_position.x, _position.y, out floor);
            if (!_shadow.enabled) return;
            _shadow.transform.position = new Vector3(_position.x, floor + .025f, 0);
            float size = Mathf.Lerp(.85f, .42f, (_position.y - floor) / 6f);
            _shadow.transform.localScale = new Vector3(size, size, 1f);
        }

        internal void Reset(int species, int stage)
        {
            if (_tiger != null && (species != 1 || stage != _stage))
            {
                _tiger.Dispose();
                _tiger = null;
            }
            if (species == 1) _tiger ??= new Placeholder.TigerGait(stage);
            _stage = stage;
            _species = species;
            _placed = false;
            _stride = _fall = _clock = _flap = _rest = 0;
            _scale = .62f + .095f * stage;
            _filter = new ContactFilter2D { useTriggers = false };
            _filter.SetNormalAngle(40, 140);
        }

        private bool Floor(float x, float ceiling, out float y)
        {
            int count = Physics2D.Raycast(new Vector2(x, ceiling), Vector2.down, _filter, _hits, 64f);
            for (int i = 0; i < count; ++i)
            {
                var hit = _hits[i];
                if (hit.distance <= 0 || hit.rigidbody && hit.rigidbody.bodyType != RigidbodyType2D.Static) continue;
                y = hit.point.y;
                return true;
            }
            y = 0;
            return false;
        }

        internal void Step(SpriteRenderer image, Sprite[] poses, Vector2 owner, Vector2 target,
            bool attacking, bool striking, bool ownerRight)
        {
            bool air = _species is 0 or 3;
            float side = attacking ? (owner.x <= target.x ? -1f : 1f) : (ownerRight ? -1f : 1f);
            float gap = attacking ? (air ? 3.4f : 1f) : (_species == 0 ? 1.86f : air ? 1.72f : 1.32f);
            float goal = target.x + side * (striking ? gap * .62f : gap);
            bool place = !_placed || (_position - owner).sqrMagnitude > 225f;
            float dt = Time.deltaTime;
            _clock += dt;
            _rest = place || attacking || Mathf.Abs(owner.x - _lastOwnerX) > .002f ? 0 : _rest + dt;
            _lastOwnerX = owner.x;
            float beat = _clock * (_species == 2 ? 2.6f : _species == 1 ? 4.8f : 3.6f);
            float idle = Mathf.SmoothStep(0, 1, (_rest - .35f) * 2);
            if (air) goal += idle * (_species == 0 ? .10f : .26f) * Mathf.Cos(beat * .7f);
            else if (_species == 2)
            {
                // Thỉnh thoảng tiến lại gần chủ, nghỉ rồi lùi về vị trí cũ.
                float cycle = Mathf.Repeat(_rest, 7f);
                float step = Mathf.SmoothStep(0, 1, (cycle - 1.4f) * 2)
                           - Mathf.SmoothStep(0, 1, (cycle - 3f) * 2);
                goal -= side * step * .27f;
            }
            float stretch = striking ? -.055f : Mathf.Sin(beat) * (air ? .014f : .024f);
            image.transform.localScale = new Vector3(_scale * (1 - stretch * .5f), _scale * (1 + stretch), 1);
            if (_tiger != null) image.transform.localScale = new Vector3(_scale, _scale * (1 + stretch * .5f), 1);
            float x = place ? goal : Mathf.MoveTowards(_position.x, goal, dt * (_species == 2 ? 7f : 9f));
            float dx = place ? 0 : x - _position.x;
            int frame;
            float y, floor = float.NaN;
            if (air)
            {
                float altitude = target.y + (attacking ? .3f : _species == 0 ? .92f : .68f)
                    + .15f * Mathf.Sin(beat) + .045f * Mathf.Sin(beat * 2.5f) - (striking ? .23f : 0);
                y = place ? altitude : Mathf.MoveTowards(_position.y, altitude, dt * 9f);
                _flap = Mathf.Repeat(_flap + dt * (_species == 3 ? 9f : 6f) + Mathf.Abs(dx) * .65f, poses.Length);
                frame = (int)_flap;
            }
            else
            {
                float foot = poses[0].pivot.y / poses[0].pixelsPerUnit * image.transform.lossyScale.y;
                // Khi theo chủ đang bay, tìm nền dưới chân thay vì nâng pet lên theo chủ.
                float ceiling = target.y + .12f;
                if (!Floor(x, ceiling, out floor))
                {
                    // Qua hố không có đáy, gọi lại ở chân chủ khi chủ đã tới bờ.
                    if (Mathf.Abs(owner.x - x) > 2f && Floor(owner.x, owner.y + .12f, out floor))
                    {
                        x = owner.x;
                        place = true;
                        dx = 0;
                    }
                    else if (_placed && Floor(_position.x, _position.y, out float ledge))
                    {
                        x = _position.x;
                        dx = 0;
                        floor = ledge;
                    }
                    else if (Floor(owner.x, owner.y + .12f, out floor)) x = owner.x;
                    else
                    {
                        image.enabled = false;
                        if (_shadow) _shadow.enabled = false;
                        _placed = false;
                        return;
                    }
                }
                y = floor + foot;
                if (!place && _position.y > y + .06f)
                {
                    _fall += 32f * dt;
                    y = Mathf.Max(y, _position.y - _fall * dt);
                }
                else _fall = 0;
                bool walking = Mathf.Abs(dx) > .0001f;
                if (_tiger == null && walking)
                    _stride = Mathf.Repeat(_stride + Mathf.Abs(dx) * 2.4f, poses.Length);
                float look = Mathf.Repeat(_rest, 4.4f);
                int relaxed = look > .8f && look < 1.1f ? 0 : 1;
                frame = striking ? 0 : walking ? (int)_stride : relaxed;
            }
            image.enabled = true;
            image.flipX = attacking || (_tiger == null && idle > 0) || Mathf.Abs(dx) < .0001f ? side > 0 : dx < 0;
            image.sprite = _tiger == null ? poses[frame] :
                _tiger.Step(Mathf.Abs(dx) * poses[0].pixelsPerUnit / image.transform.lossyScale.x,
                    dt, striking || _fall > 0);
            _position = new Vector2(x, y);
            image.transform.position = _position;
            _placed = true;
            Shadow(image, floor);
        }
    }
}
