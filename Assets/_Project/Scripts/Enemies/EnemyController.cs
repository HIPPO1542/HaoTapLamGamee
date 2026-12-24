using MaPhap.Combat;
using MaPhap.Stats;
using MaPhap.Core;
using MaPhap.World;
using UnityEngine;

namespace MaPhap.Enemies
{
    /// <summary>
    /// Quái thường: đi tuần quanh chỗ ở, bị đánh thì đuổi và đánh trả, chết rồi hồi sinh sau vài giây.
    /// Thân Kinematic và collider trigger nên người chơi đi xuyên qua được.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Damageable), typeof(StatusEffects))]
    public class EnemyController : MonoBehaviour, ICrowdControl
    {
        [SerializeField] private EnemyDefinition _definition;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Collider2D _collider;
        [SerializeField] private EnemyNameplate _nameplate;
        [Tooltip("Biên trái/phải của bục quái đứng. Bằng nhau = không giới hạn (đứng dưới đất).")]
        [SerializeField] private Vector2 _walkRange;
        [Tooltip("Đoạn bằng để tuần tra khi chưa giao chiến. Để trống dùng biên đi lại bình thường.")]
        [SerializeField] private Vector2 _patrolRange;
        [Tooltip("Tỉ lệ ra Siêu Quái riêng của chỗ này. Đơn vị %, 0 = theo loại quái.")]
        [SerializeField] private float _superChance;

        [Tooltip("Đứng trên địa hình có dốc: chân bám theo mặt đất")]
        [SerializeField] private bool _followGround;

        private readonly DamageLedger _ledger = new DamageLedger();
        private System.Random _rng;
        private Rigidbody2D _body;
        private Damageable _damageable;
        private StatusEffects _status;
        private Damageable _target, _beforeTaunt;
        private float _tauntUntil;
        private Vector2 _home;
        private float _velocityX, _speedX; // muốn đi, đang đi
        private bool _closingIn;
        private const float Accel = 16f, Brake = 22f, LungeTime = 0.22f, LungeReach = 0.24f;
        private float _patrolX, _patrolPauseUntil;
        private readonly BossChannel _channel = new BossChannel();
        private int _channelTenths;
        public float CastProgress => Mathf.Clamp01(1f - (Healing
            ? _channel.Remaining(Time.time)/Mathf.Max(.01f,CombatTuning.Current.ChannelSeconds)
            : (_hitAt-Time.time)/Mathf.Max(.01f,_definition.Windup)));
        public bool Healing => _channel.Active;
        public void ChillChannel() => _channel.Chill(Time.time);

        private float _nextAttack, _hitAt = -1f, _lungeUntil;
        private float _respawnAt;
        private int _pushSteps;
        private float _pushVelocity;
        private float _confineX, _confineRadius, _confineUntil;
        private bool _facingRight = true;
        private float _lift;
        private float _tilt, _tiltTo;
        private static readonly RaycastHit2D[] GroundHits = new RaycastHit2D[8];

        // Boss hồi sinh lâu: rời map rồi quay lại vẫn phải chờ đủ giờ.
        private string _memoryKey;
        private MapInfo _room;
        private MapDefinition _hidden;
        private Vector2 _limits;
        private EnemyDefinition _roomForm;
        private long _huntWindow;
        private HiddenMaps.Form _huntForm;

        private BeastPopulation.Slot _slot;
        public bool Youth => _huntForm?.young==true;
        internal bool CanHitYoung => Youth && !_slot.Awake && !_slot.Waiting;
        internal void ConfigureHunt(HiddenMaps.Form form, long window, BeastPopulation.Slot slot)
        {
            _huntWindow = window;
            _slot=slot;
            _huntForm = form;
            _roomForm = Instantiate(_definition);
            _roomForm.ConfigureHunt(form);
            if(slot!=null)
            {
                var frames=MaPhap.Placeholder.BeastArt.Frames(slot.Species,slot.Awake?3:1);
                // Giữ nguyên chiều cao vật lý của mẫu cũ khi đổi độ phân giải hình.
                float scale = _roomForm.BodyScale / frames[0].bounds.size.y;
                _roomForm.SetSprite(frames[0]);
                _roomForm.SetupRank(_roomForm.Rank, scale, _roomForm.AggroRange,
                    _roomForm.RespawnDelay, _roomForm.Windup, _roomForm.AttackHeight);
                var idle = slot.Species is 1 or 2 ? new[] { frames[1] } : frames;
                _roomForm.SetupFrames(idle, frames, frames, frames, System.Array.Empty<Sprite>());
            }
            _definition = _roomForm;
            _superChance = 0;
        }
        private float Leash => _hidden?.leash ?? _definition.Leash;
        private float AggroRange => _definition.AggroRange <= 0f ? 0f : _hidden?.aggroRange ?? _definition.AggroRange;
        internal bool Protected(Damageable actor) => _hidden != null && actor && _room.SafeAt(actor.transform.position.x);

        private void GiveHiddenLoot(CharacterStats actor)
        {
            if (_hidden == null || actor == null) return;
            var winner = Damageable.Find(actor);
            if (!winner || !winner.TryGetComponent<OriginJourney>(out var journey) || journey.Profile == null) return;

            var loot = HiddenMaps.Drops(_definition.Rank == EnemyRank.ThuLinh);
            var profile = journey.Profile;
            bool changed = false, full = false;
            void Roll(float percent, int first, int count = 1)
            {
                if (_rng.NextDouble() * 100 >= percent) return;
                int id = first + _rng.Next(count);
                if (!profile.Inventory.GiveDrop(profile, id)) { full = true; return; }
                changed = true;
                CombatText.Show(winner.transform.position, "+1 " + Core.OriginBag.Name(id), CombatText.Notice);
            }

            Roll(loot.upgrade, 22, 3);
            Roll(loot.gem, Core.OriginBag.FirstGem, Core.OriginBag.LastGem - Core.OriginBag.FirstGem + 1);
            Roll(loot.gear, (int)profile.Element * 4, 4);
            Roll(loot.hammer, Core.OriginBag.Hammer);
            Roll(loot.guard, Core.OriginBag.Guard);
            if (full) CombatText.Show(winner.transform.position, "Túi đầy, có vật phẩm không nhận được.", CombatText.Notice);
            if (changed) journey.Save();
        }

        private void OnDestroy()
        {
            if (_roomForm) Destroy(_roomForm);
        }

        public EnemyDefinition Definition => _definition;
        public EnemyState State { get; private set; } = EnemyState.Patrol;
        public bool IsSuper { get; private set; }
        public Damageable Target => _target;
        /// <summary>Đang vung đòn, chưa trúng.</summary>
        public bool WindingUp => _hitAt >= 0f;
        /// <summary>Thời điểm bắt đầu vung đòn gần nhất.</summary>
        public float AttackStartedAt { get; private set; } = -100f;
        private bool Animated => _definition.IdleFrames.Length > 0;
        public Vector2 Home => _home;
        /// <summary>Vào map khi Boss chưa tới giờ hồi sinh: không có xác, không diễn cảnh chết.</summary>
        public bool NotYetBack { get; private set; }
        public EnemyNameplate Nameplate => _nameplate;
        public CharacterStats Stats => _damageable.Stats;

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Setup(EnemyDefinition definition, SpriteRenderer visual, Collider2D col, EnemyNameplate nameplate)
        {
            _definition = definition;
            _visual = visual;
            _collider = col;
            _nameplate = nameplate;
        }

        /// <summary>Quái đứng trên bục cao: không đi, không bị đẩy ra ngoài mép bục.</summary>
        public void SetWalkRange(float minX, float maxX) => _walkRange = new Vector2(minX, maxX);
        public void SetPatrolRange(Vector2 range) => _patrolRange = range;

        public void SetFollowGround(bool follow) => _followGround = follow;

        public void SetSuperChance(float chance) => _superChance = chance;

        /// <summary>Cố định nguồn ngẫu nhiên (test).</summary>
        public void SetRandom(System.Random rng) => _rng = rng;

        public bool IsFlying { get; private set; }
        internal const float FlightRadius = 1.8f;

        // Gọi trước Awake trên bản sao chưa kích hoạt, không chỉnh mẫu quái gốc.
        internal void ConfigureFlight(EnemyDefinition form, float x)
        {
            IsFlying = true;
            _definition = form;
            _followGround = false;
            _walkRange = _patrolRange = new Vector2(x - FlightRadius, x + FlightRadius);
            _superChance = 0;
            var box = (BoxCollider2D)_collider;
            box.size = new Vector2(1.05f, .78f);
            box.offset = Vector2.zero;
            _nameplate.transform.localPosition = Vector3.up * .76f;
            GetComponent<FocusTarget>().Setup(form.DisplayName, _visual, box, 1.5f, form.Sprite);
        }

        private void Awake()
        {
            _rng = new System.Random(unchecked(System.Environment.TickCount * 397 ^ GetHashCode()));
            _body = GetComponent<Rigidbody2D>();
            _damageable = GetComponent<Damageable>();
            _status = GetComponent<StatusEffects>();
            _damageable.GivesTinh = !Youth;
            if(Youth) _damageable.GrowingBeast=this;
            _home = transform.position;
            if (_visual != null && _definition.Sprite != null) _visual.sprite = _definition.Sprite;
            Spawn(false);
        }

        private void Start()
        {
            _room = FindAnyObjectByType<MapInfo>();
            if (_room)
            {
                _room.PrepareRoom();
                _hidden = _room.Hidden;
            }
            if (_hidden != null)
            {
                // Không sửa tài nguyên gốc được dùng chung với bãi thường.
                bool leader = _definition.Rank is EnemyRank.Boss or EnemyRank.ThuLinh;
                _roomForm = Instantiate(_definition);
                _roomForm.name = _definition.name;
                _roomForm.ConfigureHidden(leader, HiddenMaps.Drops(leader).respawn, _hidden.aggroRange, _hidden.leaderName);
                _definition = _roomForm;
                _superChance = 0f;
                _damageable.HiddenEnemy = this;
                Vector2 area = _room.CombatBounds;
                float pad = (_collider ? _collider.bounds.extents.x : 0f) + .05f;
                _home.x = Mathf.Clamp(_home.x, area.x + pad, area.y - pad);
                _limits = new Vector2(Mathf.Max(_home.x - Leash, area.x + pad),
                    Mathf.Min(_home.x + Leash, area.y - pad));
                Spawn(false);
                _memoryKey = _room.RoomId + "/" + _definition.name;
                if (!leader) _memoryKey += System.FormattableString.Invariant($"/{_home.x:R}/{_home.y:R}");
            }
            else
            {
                if (_definition.Rank != EnemyRank.ThuLinh) return;
                _memoryKey = MapMemory.Location(gameObject) + "/" + _definition.name;
            }
            _respawnAt = MapMemory.GetRespawn(_memoryKey);
            if (_respawnAt <= Time.time) return;
            State = EnemyState.Dead;
            NotYetBack = true;
            SetVisible(false);
            if (_visual != null) _visual.enabled = false;
        }

        internal void RestoreHunt()
        {
            if(_slot!=null)
            {
                RefreshHunt();
                _channel.Restore(_slot.Channels);
                return;
            }
            var p=BossHunt.Population;
            if (p.WorldWindow!=_huntWindow || p.WorldHp<=0) return;
            if (Stats.Hp>p.WorldHp) Stats.PayHp(Stats.Hp-p.WorldHp);
            _ledger.ResumeMilestone(p.WorldMilestone);
            _channel.Restore(p.WorldUsed);
        }

        private void SaveHunt()
        {
            if(_huntWindow==0 || Stats.IsDead) return;
            if(_slot!=null)
            {
                if(Youth || _slot.Waiting) return;
                _slot.Channels=_channel.Used;
                _slot.Hp=Stats.Hp;
            }
            else
            {
                var p=BossHunt.Population;
                p.WorldWindow=_huntWindow;
                p.WorldHp=Stats.Hp;
                p.WorldMilestone=_ledger.Milestone;
                p.WorldUsed=_channel.Used;
            }
            BossHunt.Save(false);
        }

        private float _nextSpecial;
        private int _shown=-1;
        private void BeastAttack(float now,Damageable target)
        {
            if (_slot==null || Youth || now<_nextSpecial || target.Stats.IsDead) return;
            var r=CompanionRules.Data;
            int kind=_slot.Species;
            _nextSpecial=now+r.specialCd[kind];
            CombatText.Show(transform.position+Vector3.up,r.ultimate[kind],CombatText.Notice);
            if(kind==0) StartCoroutine(DragonBreath(target));
            if(kind==1)
            {
                int percent=target.Stats.Hp*4<target.Stats.MaxHp?r.burst[2]:r.burst[1];
                target.ReceiveHit(Stats.CongLuc*percent/100,false,0,Stats);
            }
            if(kind==2)
            {
                Stats.SetShield(Stats.MaxHp*12/100);
                _shieldUntil=now+5;
            }
            if(kind==3)
            {
                _status.CleanseOne();
                Stats.Heal(Stats.MaxHp/10);
                SaveHunt();
            }
        }
        private float _shieldUntil;
        private System.Collections.IEnumerator DragonBreath(Damageable target)
        {
            var start=target.transform.position;
            for(int i=0;i<5;i++)
            {
                yield return new WaitForSeconds(.4f);
                if(!target || !target.isActiveAndEnabled || target.Stats.IsDead || Stats.IsDead ||
                    (target.transform.position-start).sqrMagnitude>9) yield break;
                target.ReceiveHit(Stats.CongLuc*CompanionRules.Data.burst[0]/100,false,15,Stats);
            }
        }
        internal void RefreshHunt()
        {
            if (_slot==null || Stats.IsDead) return;
            if (_slot.Hp>Stats.Hp) Stats.Heal(_slot.Hp-Stats.Hp);
            if (_slot.Hp<Stats.Hp) Stats.PayHp(Stats.Hp-_slot.Hp);
            if (!Youth) return;
            int code=_slot.Count*2+(_slot.NextHeal>0?1:0);
            if(code==_shown) return;
            _shown=code;
            string title=_huntForm.name+" "+_slot.Count+"/"+HiddenMaps.GrowthHits+(_slot.NextHeal>0?" • Hồi phục":"");
            if (_nameplate) _nameplate.SetName(title,false);
            if (TryGetComponent<FocusTarget>(out var focus)) focus.DisplayName=title;
        }

        private void Announce(string action)
        {
            var player = FindAnyObjectByType<OriginJourney>();
            if (player) CombatText.Show(player.transform.position + Vector3.up,
                _definition.DisplayName + action + " tại " + _room.DisplayName, CombatText.Notice);
        }

        private void OnEnable()
        {
            _damageable.HitBy += OnHitBy;
            Stats.HpChanged += OnHpChanged;
        }

        private void OnDisable()
        {
            _damageable.HitBy -= OnHitBy;
            Stats.HpChanged -= OnHpChanged;
        }

        private void OnHpChanged(long hp, long max)
        {
            if (_nameplate != null) _nameplate.Refresh(Stats);
            if (!Healing || !_channel.Break(CombatTuning.Current, hp, max)) return;
            RestoreName();
            if (hp > 0) CombatText.Show(transform.position + Vector3.up, "Phá gồng!", CombatText.Notice);
        }

        /// <summary>Quái xuất hiện ở chỗ ở với chỉ số mới. Siêu Quái: HP ×5, miễn đóng băng và choáng.</summary>
        public void Spawn(bool isSuper)
        {
            _channel.Reset();
            IsSuper = isSuper;
            _ledger.Clear();
            _beforeTaunt = null;
            _tauntUntil = 0f;
            _target = null;
            _hitAt = -1f;
            _velocityX = _speedX = 0f;
            _closingIn = false;
            _pushSteps = 0;
            _confineUntil = 0f;
            Stats.ResetBase(EnemyRules.RollStats(_definition, isSuper, _rng));
            _status.ImmuneHardControl = isSuper;
            _status.IsBoss = _definition.Rank == EnemyRank.Boss;
            _body.position = _home;
            transform.position = _home;
            // Không giữ lại góc nghiêng nếu quái vừa bị hạ khi đuổi trên dốc.
            _tilt = _tiltTo = 0f;
            if ((_followGround || IsFlying) && _visual != null) _visual.transform.localRotation = Quaternion.identity;
            _patrolX = _home.x;
            _patrolPauseUntil = Time.time + 1f;
            State = EnemyState.Patrol;
            NotYetBack = false;
            SetVisible(true);
            // Phóng to quanh tâm thì nhấc lên để chân vẫn chạm đất.
            float grow = isSuper ? 1.25f : 1f;
            // Scale only the regional artwork. Feet retain their anchor and combat bounds stay unchanged.
            if (!IsFlying && _definition.Archetype!=_definition && _definition.Sprite)
            {
                float pixels=_definition.Sprite.bounds.size.y*_definition.BodyScale*32;
                var limits=_definition.Rank switch
                {
                    EnemyRank.Boss or EnemyRank.ThuLinh => new Vector2(80,112),
                    EnemyRank.TinhAnh => new Vector2(56,72),
                    _ => _definition.Sprite.bounds.size.x*_definition.BodyScale<1.5f ?
                        new Vector2(24,36) : new Vector2(36,56)
                };
                if(pixels>0) grow*=Mathf.Clamp(pixels,limits.x,limits.y)/pixels;
            }
            if (_visual != null) _visual.transform.localScale = Vector3.one * (grow * _definition.BodyScale);
            _lift = _definition.Sprite != null ? (grow - 1f) * _definition.BodyScale * _definition.Sprite.bounds.extents.y : 0f;
            var focus = GetComponent<FocusTarget>();
            if (focus != null) focus.DisplayName = isSuper ? "Siêu Quái " + _definition.DisplayName : _definition.DisplayName;
            if (_nameplate != null)
            {
                _nameplate.SetName(_hidden == null ? _definition.DisplayName :
                    (_definition.Rank == EnemyRank.ThuLinh ? "Thủ Lĩnh • " : "Tinh Anh • ") + _definition.DisplayName, isSuper);
                _nameplate.Refresh(Stats);
            }
        }

        public event System.Action<CharacterStats, int> BossMilestone
        {
            add => _ledger.Earned += value;
            remove => _ledger.Earned -= value;
        }

        public bool HasContribution(CharacterStats actor) => _ledger.Of(actor) > 0;

        private void OnHitBy(CharacterStats attacker, long dealt)
        {
            if(_slot!=null)
            {
                _slot.Hit(Stats.Hp,BossHunt.Now);
                BossHunt.Save(Stats.IsDead || Youth && _slot.Awake);
            }
            if (_status.IsBoss && _slot==null) _ledger.AddBossHit(attacker, dealt, Stats.Hp, Stats.MaxHp);
            else _ledger.Add(attacker, dealt, Stats.IsDead);
            if(_huntWindow>0) SaveHunt();
            if (Stats.IsDead || State == EnemyState.Dead) return;
            if (State == EnemyState.Chase && _target != null) return; // đang đuổi người khác thì giữ mục tiêu
            Damageable who = Damageable.Find(attacker);
            if (who == null || Protected(who) || who.Stats.IsDead) return;
            if (Mathf.Abs(who.transform.position.x - _home.x) > Leash) return;
            _target = who;
            State = EnemyState.Chase;
            _nextAttack = Mathf.Max(_nextAttack, Time.time + 0.4f);
        }

        private void RestoreName()
        {
            if (_nameplate) _nameplate.SetName(_definition.DisplayName, IsSuper);
        }

        private bool UpdateChannel(float now)
        {
            if (_hitAt >= 0f) return false;
            var rules = CombatTuning.Current;
            if (!Healing)
            {
                if (!_channel.Begin(rules, Stats.Hp, Stats.MaxHp, now)) return false;
                _channelTenths = -1;
                SaveHunt();
                _speedX = 0f;
                _lungeUntil = 0f;
                CombatText.Show(transform.position + Vector3.up, "Gồng hồi máu!", CombatText.Notice);
            }
            long amount = _channel.Complete(rules, Stats.MaxHp, now);
            if (amount > 0)
            {
                RestoreName();
                long before = Stats.Hp;
                Stats.Heal(amount);
                SaveHunt();
                CombatText.Show(transform.position + Vector3.up, "+" + (Stats.Hp - before), CombatText.Heal);
                return false;
            }
            int left = Mathf.CeilToInt(_channel.Remaining(now) * 10f);
            if (_nameplate && left != _channelTenths)
            {
                _channelTenths = left;
                _nameplate.SetName($"Gồng hồi máu {left / 10f:0.0}s", false);
            }
            return true;
        }

        private void Update()
        {
            float now = Time.time;
            if (State == EnemyState.Dead)
            {
                if (now >= _respawnAt) Spawn(EnemyRules.Chance(_superChance > 0f ? _superChance : _definition.SuperChance, _rng));
                return;
            }
            // Kiểm ở đây thay vì sự kiện Died để đòn kết liễu đã được ghi vào sổ sát thương.
            if (Stats.IsDead)
            {
                Die(now);
                return;
            }

            _velocityX = 0f;
            if(Youth && (_slot.NextHeal!=0 || _slot.Awake)) { _hitAt=-1f; return; }
            if(_shieldUntil>0 && now>=_shieldUntil) { Stats.SetShield(0); _shieldUntil=0; }
            if (_status.IsBoss && UpdateChannel(now)) return;
            if (_tauntUntil > 0f && (now >= _tauntUntil || _target == null || _target.Stats.IsDead))
            {
                if (_beforeTaunt != null && !_beforeTaunt.Stats.IsDead &&
                    Mathf.Abs(_beforeTaunt.transform.position.x - _home.x) <= Leash)
                {
                    _target = _beforeTaunt;
                    _hitAt = -1f;
                }
                _beforeTaunt = null;
                _tauntUntil = 0f;
            }
            if (State == EnemyState.Patrol && AggroRange > 0f) LookForTarget(now);
            bool alive = _target != null && _target.isActiveAndEnabled && !_target.Stats.IsDead && !Protected(_target);
            if (IsFlying && alive && _tauntUntil <= now)
            {
                Vector2 offset = (Vector2)_target.transform.position - _home;
                alive = Mathf.Abs(offset.x) <= FlightRadius + _definition.AttackRange &&
                    offset.y >= -Dive - _definition.AttackHeight && offset.y <= Rise + _definition.AttackHeight;
            }
            State = EnemyRules.Next(State, alive, alive ? Mathf.Abs(_target.transform.position.x - _home.x) : 0f,
                Mathf.Abs(transform.position.x - _home.x), Leash);
            if (State != EnemyState.Chase)
            {
                _target = _beforeTaunt = null;
                _tauntUntil = 0f;
                _hitAt = -1f;
            }

            if (!_status.CanAct) _hitAt = -1f; // đóng băng, choáng làm hụt đòn đang vung
            else if (State == EnemyState.Chase) Chase(now);
            else if (State == EnemyState.Return) MoveTo(_home.x, _definition.ChaseSpeed);
            else Patrol(now);

            if (_visual != null)
            {
                _visual.flipX = !_facingRight;
                // Nhào người tới khi ra đòn rồi thu về.
                float lunge = now < _lungeUntil ? Mathf.Sin((_lungeUntil - now) / LungeTime * Mathf.PI) * (_facingRight ? LungeReach : -LungeReach) : 0f;
                _visual.transform.localPosition = new Vector3(lunge, _lift, 0f);
                if (IsFlying)
                {
                    float pitch = Mathf.Clamp(_body.linearVelocity.y * 5f, -19f, 16f);
                    _visual.transform.localRotation = Quaternion.Euler(0, 0, _facingRight ? pitch : -pitch);
                }
                else if (_followGround)
                {
                    _tilt = Mathf.MoveTowards(_tilt, _tiltTo, 160f * Time.deltaTime);
                    _visual.transform.localRotation = Quaternion.Euler(0f, 0f, _tilt);
                }
            }
        }

        /// <summary>Tinh Anh và Boss chủ động tấn công người vào tầm.</summary>
        private void LookForTarget(float now)
        {
            Damageable who = Damageable.NearestFriendly(transform.position, AggroRange, this);
            if (who == null || Protected(who) || Mathf.Abs(who.transform.position.x - _home.x) > Leash) return;
            if (Mathf.Abs(who.transform.position.y - transform.position.y) > _definition.AttackHeight + 1.5f) return; // ở tầng khác
            _target = who;
            State = EnemyState.Chase;
            _nextAttack = Mathf.Max(_nextAttack, now + 0.6f);
        }

        public void Push(float deltaX, float duration)
        {
            if (State == EnemyState.Dead || _status.IsBoss || Mathf.Approximately(deltaX, 0f)) return;
            // Dừng trước tường; bục một chiều thì đi qua được.
            float sign = Mathf.Sign(deltaX), room = Mathf.Abs(deltaX);
            foreach (RaycastHit2D hit in Physics2D.RaycastAll(_body.position, new Vector2(sign, 0f), room + 0.5f))
                if (!hit.collider.isTrigger && !hit.collider.usedByEffector && hit.collider.GetComponentInParent<Damageable>() == null)
                    room = Mathf.Min(room, Mathf.Max(0f, hit.distance - 0.5f));
            _pushSteps = Mathf.Max(1, Mathf.RoundToInt(duration / Time.fixedDeltaTime));
            _pushVelocity = sign * room / (_pushSteps * Time.fixedDeltaTime);
        }

        // Lưu mục tiêu trước lần khiêu khích đầu, kể cả khi nhiều Thổ thay nhau giữ quái.
        public void Taunt(Damageable by, float duration)
        {
            if (duration <= 0f || by == null || by.Stats.IsDead || Stats.IsDead || State == EnemyState.Dead) return;
            if (Protected(by)) return;
            if (_tauntUntil <= Time.time) _beforeTaunt = _target;
            if (by != _target) _hitAt = -1f;
            _tauntUntil = Time.time + duration;
            _target = by;
            State = EnemyState.Chase;
        }

        public void Interrupt() => _hitAt = -1f;

        private void FixedUpdate()
        {
            float vx = 0f;
            if (State != EnemyState.Dead)
            {
                if (_pushSteps > 0)
                {
                    _pushSteps--;
                    vx = _pushVelocity;
                    _speedX = 0f;
                }
                else
                {
                    // Bị khống chế thì đứng lại ngay, còn lại lấy đà và hãm dần.
                    _speedX = _status.CanAct ? EnemyRules.NextSpeed(_speedX, _velocityX, Accel, Brake, Time.fixedDeltaTime) : 0f;
                    vx = _speedX * _status.MoveSpeedMultiplier * _status.MoveDirection;
                }
                if (Time.time < _confineUntil)
                {
                    float next = Mathf.Clamp(_body.position.x + vx * Time.fixedDeltaTime, _confineX - _confineRadius, _confineX + _confineRadius);
                    vx = (next - _body.position.x) / Time.fixedDeltaTime;
                }
            }
            if (_walkRange.y > _walkRange.x)
            {
                float next = Mathf.Clamp(_body.position.x + vx * Time.fixedDeltaTime, _walkRange.x, _walkRange.y);
                vx = (next - _body.position.x) / Time.fixedDeltaTime;
            }
            if (_hidden != null)
            {
                float next = Mathf.Clamp(_body.position.x + vx * Time.fixedDeltaTime, _limits.x, _limits.y);
                vx = (next - _body.position.x) / Time.fixedDeltaTime;
            }
            float vy = IsFlying ? FlySpeed() : _followGround ? ClimbSpeed(vx) : 0f;
            _body.linearVelocity = new Vector2(vx, vy);
        }

        private const float Dive = 1.85f, Rise = .95f;

        private float FlySpeed()
        {
            if (State == EnemyState.Dead || Healing || !_status.CanAct || _hitAt >= 0) return 0f;
            bool chase = State == EnemyState.Chase && _target;
            float y = chase
                ? Mathf.Clamp(_target.transform.position.y, _home.y - Dive, _home.y + Rise)
                : _home.y + .32f * Mathf.Sin(Time.fixedTime * 2.5f + _home.x);
            float speed = (chase ? _definition.ChaseSpeed : _definition.PatrolSpeed) * _status.MoveSpeedMultiplier;
            return Mathf.Clamp((y - _body.position.y) * 6f, -speed, speed);
        }

        /// <summary>Vận tốc lên xuống để chân chạm mặt đất ở bước kế tiếp. Người nghiêng theo dốc.</summary>
        private float ClimbSpeed(float vx)
        {
            float feet = _definition.Sprite.bounds.extents.y * _definition.BodyScale;
            var from = new Vector2(_body.position.x + vx * Time.fixedDeltaTime, _body.position.y - feet + 0.6f);
            int n = Physics2D.Raycast(from, Vector2.down, new ContactFilter2D { useTriggers = false }, GroundHits, 3f);
            for (int i = 0; i < n; i++) // đã xếp gần trước
            {
                RaycastHit2D hit = GroundHits[i];
                if (hit.collider.usedByEffector || hit.distance <= 0f || hit.rigidbody != null && hit.rigidbody.bodyType != RigidbodyType2D.Static) continue;
                _tiltTo = Mathf.Clamp(-Mathf.Atan2(hit.normal.x, hit.normal.y) * Mathf.Rad2Deg, -38f, 38f);
                return Mathf.Clamp((hit.point.y + feet - _body.position.y) / Time.fixedDeltaTime, -12f, 12f);
            }
            return 0f;
        }

        public void Confine(float centerX, float radius, float duration)
        {
            if (State == EnemyState.Dead || _status.ImmuneHardControl) return;
            _confineX = centerX;
            _confineRadius = radius;
            _confineUntil = Time.time + duration;
        }

        private void Patrol(float now)
        {
            if (IsFlying)
            {
                // Đường bay khép kín, không dừng lại như quái đi bộ ở mép tuần tra.
                float speed = _definition.PatrolSpeed;
                float phase = Time.fixedTime * speed / FlightRadius + _home.x;
                float goal = _home.x + FlightRadius * Mathf.Sin(phase);
                _velocityX = Mathf.Clamp((goal - transform.position.x) * 6f, -speed, speed);
                if (Mathf.Abs(_velocityX) > .12f) _facingRight = _velocityX > 0;
                return;
            }
            if (now < _patrolPauseUntil) return;
            if (Mathf.Abs(_patrolX - transform.position.x) <= 0.1f)
            {
                _patrolPauseUntil = now + 0.8f + (float)_rng.NextDouble() * 1.7f;
                _patrolX = _home.x + ((float)_rng.NextDouble() * 2f - 1f) * _definition.PatrolRadius;
                if (_patrolRange.y > _patrolRange.x) _patrolX = Mathf.Clamp(_patrolX, _patrolRange.x, _patrolRange.y);
                if (_walkRange.y > _walkRange.x) _patrolX = Mathf.Clamp(_patrolX, _walkRange.x, _walkRange.y); // khỏi đứng ủn ở mép bục
                return;
            }
            MoveTo(_patrolX, _definition.PatrolSpeed);
        }

        private void Chase(float now)
        {
            Vector2 d = _target.transform.position - transform.position;
            if (_hitAt >= 0f) // đang vung đòn
            {
                if (now < _hitAt) return;
                _hitAt = -1f;
                _lungeUntil = now + LungeTime;
                // Rời tầm trong lúc quái vung thì né được đòn.
                if (InReach(d, 1.15f))
                {
                    DamageRoll roll = DamageCalculator.Roll(Stats.CongLuc, _status.IsBoss ? 100f * CombatTuning.Current.BossAttack : 100f, Stats.ChiMang, _rng);
                    int counter = 0;
                    if (TryGetComponent<Elements.ElementAffinity>(out var source) &&
                        _target.TryGetComponent<Elements.PlayerElement>(out var player) && player.Current)
                    {
                        int strength = player.Current.CounterStrength(_status.IsBoss, false);
                        counter = Elements.ElementCounter.DamagePercent(source.Type, player.Current.Type, strength);
                    }
                    if (_slot!=null && !Youth && now>=_nextSpecial) BeastAttack(now,_target);
                    else _target.ReceiveHit(roll.Amount, roll.Critical, 0, Stats, counter);
                }
                return;
            }
            if (Mathf.Abs(d.x) > 0.25f) _facingRight = d.x > 0f; // người ở ngay trên đầu thì không lật qua lật lại
            if (InReach(d, 1f) && now >= _nextAttack)
            {
                _hitAt = now + _definition.Windup;
                AttackStartedAt = now;
                _nextAttack = now + _definition.AttackInterval / Mathf.Max(0.1f, _status.AttackSpeedMultiplier);
                return;
            }
            // Vào sát rồi mới dừng, người đi ra gần hết tầm mới đuổi tiếp: không đi một bước dừng một bước.
            _closingIn = Mathf.Abs(d.x) > _definition.AttackRange * (_closingIn ? 0.75f : 0.95f);
            if (_closingIn)
                MoveTo(_target.transform.position.x, _definition.ChaseSpeed);
        }

        private bool InReach(Vector2 d, float scale) =>
            Mathf.Abs(d.x) <= _definition.AttackRange * scale && Mathf.Abs(d.y) <= _definition.AttackHeight;

        private void MoveTo(float x, float speed)
        {
            float dx = x - transform.position.x;
            if (Mathf.Abs(dx) <= 0.05f) return;
            _facingRight = dx > 0f;
            _velocityX = Mathf.Sign(dx) * EnemyRules.ArriveSpeed(Mathf.Abs(dx), speed, Brake, Time.fixedDeltaTime);
        }

        private void Die(float now)
        {
            _channel.Reset();
            State = EnemyState.Dead;
            _target = null;
            _hitAt = -1f;
            _velocityX = 0f;
            if (_huntWindow != 0)
            {
                if (_slot==null) BossHunt.Record(_huntWindow);
                else if (!Youth && Damageable.Find(_ledger.LastHit) is Damageable killer &&
                    killer.TryGetComponent<OriginJourney>(out var winner))
                {
                    winner.Profile.Pass.Award(winner.Profile,_slot.Species,_ledger.Top==winner.Stats,
                        _ledger.Of(winner.Stats)*20>=Stats.MaxHp);
                    winner.Save();
                    CombatText.Show(killer.transform.position,"Khế ước mới • Mở Linh Thú",CombatText.Heal);
                }
                _respawnAt = float.PositiveInfinity;
                Announce(" đã bị hạ");
            }
            else
            {
                _respawnAt = now + _definition.RespawnDelay;
                if (_memoryKey != null) MapMemory.SetRespawn(_memoryKey, _respawnAt);
            }
            if (_huntWindow==0 && Damageable.Find(_ledger.LastHit) is Damageable last &&
                last.TryGetComponent<OriginJourney>(out var journey))
                journey.Profile.Pass.Count(journey.Here,_definition);
            GiveHiddenLoot(_ledger.LastHit);
            long gold = EnemyRules.RollGold(_definition, _rng);
            if (_hidden != null && gold <= 0)
                gold = HiddenMaps.Drops(_definition.Rank == EnemyRank.ThuLinh).minGold;
            if (gold > 0)
            {
                float feet = _collider != null ? _collider.bounds.min.y : transform.position.y;
                GoldPickup.Spawn(new Vector3(transform.position.x, feet + 0.2f, 0f), gold, _ledger.LastHit, _definition.GoldSprite, _status.IsBoss);
            }
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            // Có hoạt ảnh chết thì EnemyAnimator diễn xong mới ẩn hình.
            if (_visual != null && (visible || !Animated)) _visual.enabled = visible;
            if (_collider != null) _collider.enabled = visible;
            if (_nameplate != null) _nameplate.gameObject.SetActive(visible);
        }
    }
}
