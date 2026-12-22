using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Hình tạm thời mờ dần rồi tái sử dụng (tàn ảnh, tia sét), không đổi cỡ.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class FadeOut : MonoBehaviour
    {
        private static readonly Core.ScenePool<FadeOut> Pool = new(96);
        private Material _original;
        private SpriteRenderer _renderer;
        private Color _color;
        private float _duration = 0.3f, _time;

        public static SpriteRenderer Spawn(string name, Sprite sprite, Vector3 position, Color color, float duration, int order)
        {
            var f = Pool.Rent(name);
            f.transform.SetPositionAndRotation(position, Quaternion.identity);
            f.transform.localScale = Vector3.one;
            f._time = 0;
            var sr = f._renderer ? f._renderer : f.GetComponent<SpriteRenderer>();
            if (!f._renderer) f._original = sr.sharedMaterial;
            else sr.sharedMaterial = f._original;
            sr.flipX = sr.flipY = false;
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            f._renderer = sr;
            f._color = color;
            f._duration = Mathf.Max(0.05f, duration);
            return sr;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time >= _duration)
            {
                if (TryGetComponent<FrameFx>(out var fx)) fx.enabled = false;
                if (TryGetComponent<Drift>(out var drift)) drift.enabled = false;
                Pool.Return(this);
                return;
            }
            Color c = _color;
            c.a *= 1f - _time / _duration;
            _renderer.color = c;
        }
    }
}
