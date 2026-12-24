using UnityEngine;

namespace MaPhap.Enemies
{
    public enum EnemyRank { Thuong, TinhAnh, Boss, ThuLinh }

    /// <summary>Số liệu một loại quái. HP, Công Lực, Vàng, hồi sinh theo bảng quái trong tài liệu thế giới (15/12).</summary>
    [CreateAssetMenu(menuName = "MaPhap/Enemy Definition", fileName = "Enemy")]
    public class EnemyDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName = "Quái";
        [SerializeField] private EnemyDefinition _archetype;
        public EnemyDefinition Archetype => _archetype != null ? _archetype : this;
        [Tooltip("Hình quay mặt sang phải")]
        [SerializeField] private Sprite _sprite;

        [Header("Hoạt ảnh (quay mặt sang phải). Trống = dùng một hình")]
        [SerializeField] private Sprite[] _idleFrames = new Sprite[0];
        [SerializeField] private Sprite[] _moveFrames = new Sprite[0];
        [SerializeField] private Sprite[] _attackFrames = new Sprite[0];
        [SerializeField] private Sprite[] _hurtFrames = new Sprite[0];
        [SerializeField] private Sprite[] _dieFrames = new Sprite[0];

        [Header("Hạng")]
        [SerializeField] private EnemyRank _rank;
        [Tooltip("Cỡ thân so với hình (Tinh Anh 1,4)")]
        [SerializeField] private float _bodyScale = 1f;
        [Tooltip("Tự đánh người vào trong khoảng này (unit). 0 = bị động")]
        [SerializeField] private float _aggroRange;

        [Header("Chỉ số (ngẫu nhiên trong khoảng mỗi lần xuất hiện)")]
        [SerializeField] private long _hpMin = 100;
        [SerializeField] private long _hpMax = 100;
        [SerializeField] private long _congLucMin = 10;
        [SerializeField] private long _congLucMax = 10;
        [SerializeField] private long _giap;

        [Header("Di chuyển (unit, unit/giây) - SỐ TẠM")]
        [SerializeField] private float _patrolRadius = 2.5f;
        [SerializeField] private float _patrolSpeed = 1.2f;
        [SerializeField] private float _chaseSpeed = 2.8f;
        [Tooltip("Mục tiêu rời chỗ ở của quái quá khoảng này thì quái bỏ đuổi")]
        [SerializeField] private float _leash = 13f;

        [Header("Đánh - SỐ TẠM")]
        [SerializeField] private float _attackRange = 1.25f;
        [SerializeField] private float _attackHeight = 1.2f;
        [Tooltip("Giây giữa hai đòn")]
        [SerializeField] private float _attackInterval = 2f;
        [Tooltip("Vung bao lâu thì trúng, để người chơi kịp né")]
        [SerializeField] private float _windup = 0.3f;

        [Header("Hồi sinh")]
        [SerializeField] private float _respawnDelay = 5f;
        [Tooltip("% ra Siêu Quái khi hồi sinh")]
        [SerializeField] private float _superChance = 2f;
        [SerializeField] private int _superHpMultiplier = 5;

        [Header("Vàng")]
        [SerializeField] private float _goldChance = 75f;
        [SerializeField] private long _goldMin;
        [SerializeField] private long _goldMax;
        [SerializeField] private Sprite _goldSprite;

        public string DisplayName => _displayName;
        public Sprite Sprite => _sprite;
        public Sprite[] IdleFrames => _idleFrames;
        public Sprite[] MoveFrames => _moveFrames;
        public Sprite[] AttackFrames => _attackFrames;
        public Sprite[] HurtFrames => _hurtFrames;
        public Sprite[] DieFrames => _dieFrames;
        public EnemyRank Rank => _rank;

        // Chỉ gọi trên bản sao cho địa điểm hiện tại, không đổi asset dùng chung.
        internal void ConfigureHunt(World.HiddenMaps.Form form)
        {
            _rank = form.young ? EnemyRank.Thuong : EnemyRank.Boss;
            if(form.young || form.contract>0) _giap=form.armor;
            if(form.young) _goldMin=_goldMax=0;
            _displayName = form.name;
            _hpMin = _hpMax = form.hp;
            _congLucMin = _congLucMax = form.attack;
            _superChance = 0;
        }

        internal void ConfigureHidden(bool leader, float delay, float aggro, string leaderName)
        {
            _rank = leader ? EnemyRank.ThuLinh : EnemyRank.TinhAnh;
            if (leader && !string.IsNullOrEmpty(leaderName)) _displayName = leaderName;
            _respawnDelay = delay;
            _aggroRange = aggro;
            _superChance = 0f;
        }
        public float BodyScale => _bodyScale;
        public float AggroRange => _aggroRange;
        public long HpMin => _hpMin;
        public long HpMax => _hpMax;
        public long CongLucMin => _congLucMin;
        public long CongLucMax => _congLucMax;
        public long Giap => _giap;
        public float PatrolRadius => _patrolRadius;
        public float PatrolSpeed => _patrolSpeed;
        public float ChaseSpeed => _chaseSpeed;
        public float Leash => _leash;
        public float AttackRange => _attackRange;
        public float AttackHeight => _attackHeight;
        public float AttackInterval => _attackInterval;
        public float Windup => _windup;
        public float RespawnDelay => _respawnDelay;
        public float SuperChance => _superChance;
        public int SuperHpMultiplier => _superHpMultiplier;
        public float GoldChance => _goldChance;
        public long GoldMin => _goldMin;
        public long GoldMax => _goldMax;
        public Sprite GoldSprite => _goldSprite;

        /// <summary>Tool Editor gán khung hình.</summary>
        public void SetupFrames(Sprite[] idle, Sprite[] move, Sprite[] attack, Sprite[] hurt, Sprite[] die)
        {
            _idleFrames = idle;
            _moveFrames = move;
            _attackFrames = attack;
            _hurtFrames = hurt;
            _dieFrames = die;
        }

        public void SetSprite(Sprite sprite) => _sprite = sprite;
        public void SetRegionalForm(EnemyDefinition source, string displayName, Sprite[] poses, float width)
        {
            _archetype = source;
            _displayName = displayName;
            _sprite = poses[0];
            _bodyScale = width / _sprite.bounds.size.x;
            SetupFrames(new[] { poses[0] }, new[] { poses[1], poses[0], poses[2], poses[0] },
                new[] { poses[0], poses[2], poses[3], poses[3], poses[1] },
                new[] { poses[2], poses[0] }, new[] { poses[1], poses[2] });
        }
        public void SetSuperChance(float percent) => _superChance = percent;

        /// <summary>Tool Editor gán hạng khi tạo asset. Tinh Anh và Boss không ra Siêu Quái.</summary>
        public void SetupRank(EnemyRank rank, float bodyScale, float aggroRange, float respawnDelay, float windup, float attackHeight)
        {
            _rank = rank;
            _bodyScale = bodyScale;
            _aggroRange = aggroRange;
            _respawnDelay = respawnDelay;
            _windup = windup;
            _attackHeight = attackHeight;
            _superChance = 0f;
        }

        /// <summary>Tool Editor gán dữ liệu khi tạo asset.</summary>
        public void Setup(string displayName, Sprite sprite, Sprite goldSprite, long hpMin, long hpMax,
            long congLucMin, long congLucMax, long goldMin, long goldMax, float chaseSpeed, float attackRange)
        {
            _displayName = displayName;
            _sprite = sprite;
            _goldSprite = goldSprite;
            _hpMin = hpMin;
            _hpMax = hpMax;
            _congLucMin = congLucMin;
            _congLucMax = congLucMax;
            _goldMin = goldMin;
            _goldMax = goldMax;
            _chaseSpeed = chaseSpeed;
            _attackRange = attackRange;
        }
    }
}
