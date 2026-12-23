using MaPhap.Elements;
using MaPhap.Skills;
using UnityEngine;

namespace MaPhap.Combat
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class CombatTuning : ScriptableObject
    {
        private static CombatTuning _current;
        public static CombatTuning Current => _current ? _current : _current = Resources.Load<CombatTuning>("CombatTuning");

        [SerializeField] private float[] _damage;
        [SerializeField] private float[] _guard;
        [SerializeField] private float _lockSeconds, _lockCooldown, _fireMultiplier, _exposure, _exposureSeconds;
        [SerializeField] private float _bossAttack, _channelSeconds;
        [SerializeField] private int[] _thresholds;
        [SerializeField] private int _breakPermille, _healPermille, _chilledPermille;

        public float LockSeconds => _lockSeconds;
        public float LockCooldown => _lockCooldown;
        public float FireMultiplier => _fireMultiplier;
        public float Exposure => _exposure;
        public float ExposureSeconds => _exposureSeconds;
        public float BossAttack => _bossAttack;
        public float ChannelSeconds => _channelSeconds;
        public int BreakPermille => _breakPermille;
        public int HealPermille(bool chilled) => chilled ? _chilledPermille : _healPermille;
        public bool CanChannel(int used, long hp, long max) =>
            hp > 0 && used < _thresholds.Length && hp * 100m <= max * (decimal)_thresholds[used];

        public static int Stage(SkillUnlocks skills) =>
            !skills ? -1 : skills.IsUnlocked(8) ? 2 : skills.IsUnlocked(6) ? 1 : skills.IsUnlocked(5) ? 0 : -1;

        public float Damage(ElementType type, int stage) => stage < 0 ? 1f : _damage[stage * 5 + (int)type];
        public float Taken(ElementType type, int stage) => stage < 0 ? 1f : 1f - _guard[stage * 5 + (int)type];
    }
}
