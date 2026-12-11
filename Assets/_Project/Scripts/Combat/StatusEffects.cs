using UnityEngine;

namespace MaPhap.Combat
{
    /// <summary>Gắn lên vật nhận đòn để chịu hiệu ứng hệ (đốt, chậm, yếu). Đốt bỏ qua Giáp.</summary>
    [RequireComponent(typeof(Damageable))]
    public class StatusEffects : MonoBehaviour
    {
        private readonly StatusEffectState _state = new StatusEffectState();
        private Damageable _damageable;

        public StatusEffectState State => _state;
        public float MoveSpeedMultiplier => _state.MoveSpeedMultiplier(Time.time);
        public float OutgoingDamageMultiplier => _state.OutgoingDamageMultiplier(Time.time);

        private void Awake() => _damageable = GetComponent<Damageable>();

        public void ApplyBurn(long totalDamage, float duration) => _state.ApplyBurn(totalDamage, duration, Time.time);
        public void ApplySlow(int percent, float duration) => _state.ApplySlow(percent, duration, Time.time);
        public void ApplyWeaken(int percent, float duration) => _state.ApplyWeaken(percent, duration, Time.time);

        private void Update()
        {
            if (_damageable == null) return;
            if (_damageable.Stats.IsDead)
            {
                _state.Clear();
                return;
            }
            long burn = _state.TickBurn(Time.time);
            if (burn > 0) _damageable.ReceiveHit(burn, false, 100);
        }
    }
}
