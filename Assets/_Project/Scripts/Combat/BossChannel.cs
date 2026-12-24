using System;

namespace MaPhap.Combat
{
    public sealed class BossChannel
    {
        private int _used;
        private long _startHp;
        private float _end;
        private bool _chilled;
        public bool Active { get; private set; }
        public int Used => _used;
        public void Restore(int used) { Reset(); _used=Math.Clamp(used,0,2); }
        public float Remaining(float now) => Math.Max(0f, _end - now);

        public void Reset()
        {
            Active = false;
            _used = 0;
        }

        public bool Begin(CombatTuning rules, long hp, long max, float now)
        {
            if (Active || !rules.CanChannel(_used, hp, max)) return false;
            _used++;
            Active = true;
            _startHp = hp;
            _end = now + rules.ChannelSeconds;
            _chilled = false;
            return true;
        }

        public void Chill(float now)
        {
            if (Active && now < _end) _chilled = true;
        }

        public bool Break(CombatTuning rules, long hp, long max)
        {
            if (!Active || (_startHp - hp) * 1000m < max * (decimal)rules.BreakPermille) return false;
            Active = false;
            return true;
        }

        public long Complete(CombatTuning rules, long max, float now)
        {
            if (!Active || now < _end) return 0;
            Active = false;
            return Math.Max(1L, (long)(max * (decimal)rules.HealPermille(_chilled) / 1000m));
        }
    }
}
