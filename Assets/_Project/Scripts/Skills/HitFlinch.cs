using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Hình của vật trúng đòn giật về sau và ngả người rồi bật lại. Chỉ đổi hình con, vị trí thật giữ nguyên.</summary>
    [DefaultExecutionOrder(-50)] // trả hình về gốc trước khi EnemyController đặt tư thế của nó
    public class HitFlinch : MonoBehaviour
    {
        private const float Duration = 0.16f;

        private Transform _visual;
        private float _time = Duration, _offset;

        private float _nextRemoteFlash;

        internal static bool AllowRemoteFlash(Damageable target)
        {
            if (!target.TryGetComponent(out HitFlinch view)) return true;
            if (Time.time < view._nextRemoteFlash) return false;
            view._nextRemoteFlash = Time.time + 0.05f;
            return true;
        }

        public bool Playing => _time < Duration;

        public static void Play(Damageable target, float dir, float amount)
        {
            if (target == null || target.Visual == null || target.Visual.transform == target.transform) return;
            if (!target.TryGetComponent(out HitFlinch f)) f = target.gameObject.AddComponent<HitFlinch>();
            f._visual = target.Visual.transform;
            f._offset = (dir >= 0f ? 1f : -1f) * amount;
            f._time = 0f;
        }

        private void Update()
        {
            if (_time >= Duration) return;
            _visual.localPosition = Vector3.zero;
            _visual.localRotation = Quaternion.identity;
            _time += Time.deltaTime;
        }

        private void LateUpdate()
        {
            if (_time >= Duration) return;
            float k = 1f - _time / Duration;
            _visual.localPosition += new Vector3(_offset * k + Mathf.Sin(_time * 110f) * 0.04f * k, 0f, 0f);
            _visual.localRotation = Quaternion.Euler(0f, 0f, -_offset * 45f * k);
        }
    }
}
