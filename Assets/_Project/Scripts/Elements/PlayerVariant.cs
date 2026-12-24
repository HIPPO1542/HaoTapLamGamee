namespace MaPhap.Elements
{
    /// <summary>Hệ Dị Biến đang dùng cho ô 6–7 (mở ở Đột phá lần 1). Bản thử: phím R đổi.</summary>
    public class PlayerVariant : SwitchableChoice<VariantDefinition>
    {
        protected override bool Available(VariantDefinition item) => item != null && item.Type != VariantType.Phong;

        private int _marks;
        private float _expires, _nextBasic;
        private PlayerElement _element;
        private PlayerDomain _domain;
        private Skills.SkillUnlocks _skills;

        private void Start()
        {
            Changed += ResetMarks;
            if (TryGetComponent<Stats.CharacterStatsComponent>(out var stats)) stats.Stats.Died += ResetMarks;
        }

        private void ResetMarks()
        {
            _marks = 0;
            _expires = _nextBasic = 0f;
        }

        public int Marks => Current && Current.Type == VariantType.Loi && UnityEngine.Time.time < _expires ? _marks : 0;

        public float Factor()
        {
            if (!_skills) _skills = GetComponent<Skills.SkillUnlocks>();
            if (!_skills || !_skills.IsUnlocked(8) || !Current) return 1f;
            if (!_element) _element = GetComponent<PlayerElement>();
            if (!_domain) _domain = GetComponent<PlayerDomain>();
            return _element && _element.Current && _domain && _domain.Current
                ? Current.Factor(_element.Current.Type, _domain.Current.Type) : 1f;
        }

        public void GainMarks(bool basic)
        {
            float now = UnityEngine.Time.time;
            if (!Current || Current.Type != VariantType.Loi || basic && now < _nextBasic) return;
            if (!_skills) _skills = GetComponent<Skills.SkillUnlocks>();
            if (!_skills || !_skills.IsUnlocked(6)) return;
            if (basic) _nextBasic = now + 1f;
            _marks = System.Math.Min(Current.Control.MaxMarks, Marks + (basic ? 1 : 2));
            _expires = now + Current.Control.MarkSeconds;
        }

        public void RemoveMarks(int count) => _marks = System.Math.Max(0, Marks - count);

    }
}
