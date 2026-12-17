using System;
using System.Collections;
using UnityEngine;

namespace MaPhap.Combat
{
    /// <summary>
    /// Nhận hồi máu theo nhịp của Kết Giới Mộc Linh. Nhiều người cùng đặt lên một người thì không chạy song song:
    /// trong lúc chờ, lần sau chỉ làm mới các nhịp, không hồi ngay hay giải hiệu ứng thêm.
    /// </summary>
    public class HealReceiver : MonoBehaviour
    {
        private Damageable _body;
        private float _instantReadyAt = float.NegativeInfinity;
        private float _runUntil, _percent;
        private Coroutine _run;

        private void Awake() => _body = GetComponent<Damageable>();

        /// <param name="tick">(% HP tối đa của nhịp, nhịp thứ mấy), mỗi giây một nhịp.</param>
        /// <returns>true nếu lần này được hồi ngay và giải hiệu ứng.</returns>
        public bool Receive(float percentPerTick, float duration, Action<float, int> tick)
        {
            bool instant = Time.time >= _instantReadyAt;
            if (instant) _instantReadyAt = Time.time + duration;
            _percent = Time.time < _runUntil ? Mathf.Max(_percent, percentPerTick) : percentPerTick;
            _runUntil = Time.time + duration;
            if (_run != null) StopCoroutine(_run);
            _run = StartCoroutine(Run(Mathf.RoundToInt(duration), tick));
            return instant;
        }

        private IEnumerator Run(int count, Action<float, int> tick)
        {
            float start = Time.time;
            for (int i = 1; i <= count; i++)
            {
                while (Time.time - start < i - 0.001f)
                {
                    yield return null;
                    if (!_body.Stats.IsDead) continue;
                    Clear();
                    yield break;
                }
                tick(_percent, i);
            }
            _run = null;
        }

        /// <summary>Chết hoặc bị tắt thì mất phần còn lại, lần nhận sau tính như mới.</summary>
        private void Clear()
        {
            _run = null;
            _runUntil = 0f;
            _instantReadyAt = float.NegativeInfinity;
        }

        private void OnDisable() => Clear();
    }
}
