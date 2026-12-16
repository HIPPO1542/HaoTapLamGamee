using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Combat
{
    /// <summary>
    /// Gắn lên nhân vật/quái để chịu hiệu ứng hệ. Chảy máu là sát thương vật lý (bị Giáp trừ),
    /// thiêu đốt bỏ qua Giáp. Di chuyển và kỹ năng đọc CanAct / CanFly / hệ số tốc độ ở đây.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class StatusEffects : MonoBehaviour
    {
        [Tooltip("Boss: thiêu đốt mỗi giây bị giới hạn")]
        [SerializeField] private bool _isBoss;

        private readonly StatusEffectState _state = new StatusEffectState();
        private Damageable _damageable;
        // Người gây gần nhất, để sát thương theo giây vẫn tính TL/TN cho đúng người.
        private CharacterStats _bleedSource, _burnSource;

        public StatusEffectState State => _state;
        public bool IsBoss { get => _isBoss; set => _isBoss = value; }
        /// <summary>Siêu Quái: không bị đóng băng hay choáng.</summary>
        public bool ImmuneHardControl { get; set; }
        public bool CanAct => _state.CanAct(Time.time);
        public bool CanMove => _state.CanMove(Time.time);
        public bool CanFly => _state.CanFly(Time.time);
        public float MoveSpeedMultiplier => _state.MoveSpeedMultiplier(Time.time) * Skills.DomainField.SpeedFactor(_damageable);
        public float AttackSpeedMultiplier => _state.AttackSpeedMultiplier(Time.time);
        public float CritTakenMultiplier => _state.CritTakenMultiplier(Time.time);
        public int GiapReducePercent => _state.GiapReducePercent(Time.time);

        private void Awake() => _damageable = GetComponent<Damageable>();

        public void ApplyBleed(float duration, int critTakenPercent, long tickDamage, CharacterStats source = null)
        {
            _bleedSource = source;
            _state.ApplyBleed(duration, critTakenPercent, tickDamage, Time.time);
        }
        public void ApplyPoison(float duration, int giapPercent, int healPercent)
        {
            _state.ApplyPoison(duration, giapPercent, healPercent, Time.time);
            SyncHealReduction();
        }
        public bool ApplyFreeze(float duration, int slowPercent, float slowDuration) =>
            !ImmuneHardControl && _state.ApplyFreeze(duration, slowPercent, slowDuration, Time.time);
        public void ApplySlow(int percent, float duration) => _state.ApplySlow(percent, duration, Time.time);
        public bool CleanseOne() => _state.CleanseOne(Time.time);
        public void ClearSlow() => _state.ClearSlow();
        public void ClearBurn() => _state.ClearBurn();
        public void BlockSlow(float duration) => _state.BlockSlow(duration, Time.time);
        public void ApplyBurn(float duration, float maxHpPercent, long bossCap, CharacterStats source = null)
        {
            _burnSource = source;
            _state.ApplyBurn(duration, maxHpPercent, bossCap, Time.time);
        }
        public bool ApplyDomainStun(float duration) =>
            (IsBoss || !ImmuneHardControl) && _state.ApplyStun(duration, 0f, Time.time);

        public bool ApplyStun(float duration, float noFlyDuration) =>
            !ImmuneHardControl && _state.ApplyStun(duration, noFlyDuration, Time.time);

        public bool ApplyParalyze(float duration, int attackSlowPercent, float attackSlowDuration) =>
            !ImmuneHardControl && _state.ApplyParalyze(duration, attackSlowPercent, attackSlowDuration, Time.time);
        public bool ApplyRoot(float duration) => !ImmuneHardControl && _state.ApplyRoot(duration, Time.time);
        public void ApplyWither(int healReducePercent, float duration) => _state.ApplyWither(healReducePercent, duration, Time.time);

        public void ApplyConfuse(float duration) { if (!ImmuneHardControl) _state.ApplyConfuse(duration, Time.time); }
        public void ApplyGiapBreak(int percent, float duration) => _state.ApplyGiapBreak(percent, duration, Time.time);
        public float MoveDirection => _state.MoveDirection(Time.time);

        private void Update()
        {
            if (_damageable == null) return;
            if (_damageable.Stats.IsDead)
            {
                _state.Clear();
                SyncHealReduction();
                return;
            }
            DotDamage dot = _state.Tick(Time.time, _damageable.Stats.MaxHp, _isBoss);
            if (dot.Physical > 0) _damageable.ReceiveHit(dot.Physical, false, 0, _bleedSource);
            if (dot.True > 0) _damageable.ReceiveHit(dot.True, false, 100, _burnSource);
            SyncHealReduction();
        }

        private void SyncHealReduction()
        {
            if (_damageable != null) _damageable.Stats.HealReductionPercent = _state.HealReducePercent(Time.time);
        }
    }
}
