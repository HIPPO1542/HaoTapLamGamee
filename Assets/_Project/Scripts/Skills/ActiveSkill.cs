using MaPhap.Server.Skills;
using System;
using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Skills
{
    /// <summary>
    /// Khung chung cho mọi ô kỹ năng: cấp, khóa/mở ô, tốn KI, hồi chiêu, bị choáng/đóng băng thì không dùng được.
    /// Mỗi ô kế thừa và chỉ viết phần riêng của chiêu.
    /// </summary>
    [NoAutoStaticsCleanup]
    public abstract class ActiveSkill : MonoBehaviour
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureHit = new Unity.Profiling.ProfilerMarker("MaPhap.Hit");
        [SerializeField] protected SkillDefinition _skill;
        [Tooltip("Cấp kỹ năng 1–7 (trần theo đột phá)")]
        [SerializeField, Range(1, 7)] protected int _level = 1;
        [SerializeField] protected PlayerMotor2D _motor;
        [SerializeField] protected CharacterStatsComponent _stats;
        [Tooltip("Hệ đang dùng: đổi sát thương, hiệu ứng lên mục tiêu và hình hiệu ứng")]
        [SerializeField] protected PlayerElement _element;
        [Tooltip("Để trống = luôn mở")]
        [SerializeField] protected SkillUnlocks _unlocks;

        [Header("Hình (hình tạm, thay được)")]
        [SerializeField] protected SpriteRenderer _body;
        [SerializeField] protected float _poseDuration = 0.2f;

        protected readonly SkillCooldown _cooldown = new SkillCooldown();
        protected System.Random _rng = new System.Random();
        protected StatusEffects _myStatus;
        protected PlayerFocus _focus;
        protected Damageable Chosen => _focus != null ? _focus.Chosen : null;
        internal Damageable CastTarget { get; private set; }

        protected bool LockInRange(float range)
        {
            Damageable locked = Chosen;
            if (locked == null) return true;
            if (SkillTargets.IsFoe(locked) && Vector2.Distance(transform.position, locked.transform.position) <= range) return true;
            Notice("Mục tiêu ngoài tầm");
            return false;
        }
        protected CombatBuffs _buffs;
        private Sprite _idleSprite;
        private PlayerAnimator _animator;
        private Coroutine _poseRoutine;

        /// <summary>Chiêu trúng trực tiếp một mục tiêu (không gồm phần lan và sát thương theo giây).</summary>
        public event Action<Damageable> DirectHit;
        /// <summary>Chiêu vừa được dùng (đã trừ KI, bắt đầu hồi).</summary>
        public event Action<ActiveSkill> Used;
        protected void RaiseDirectHit(Damageable target) => DirectHit?.Invoke(target);
        /// <summary>(mục tiêu, kết quả) mỗi lần chiêu gây sát thương, gồm cả từng nhịp của vùng.</summary>
        public event Action<Damageable, SkillHitResult> Hit;
        protected void RaiseHit(Damageable target, SkillHitResult result) => Hit?.Invoke(target, result);

        /// <summary>Icon trên thanh kỹ năng (ô 2 trở đi đổi theo hệ).</summary>
        public virtual Sprite Icon => null;
        public virtual string Title => _skill != null ? _skill.DisplayName : "";
        /// <summary>Mô tả ngắn cho tab Kỹ năng.</summary>
        public virtual string Describe() => "";
        /// <summary>Dùng chiêu nếu đủ điều kiện (ô 2 trở đi).</summary>
        public virtual bool TryCast() => false;

        public SkillDefinition Definition => _skill;
        public int Level => _level;
        public PlayerElement Element => _element;
        public ElementDefinition CurrentElement => _element != null ? _element.Current : null;
        public bool Unlocked => _unlocks == null || _skill == null || _unlocks.IsUnlocked(_skill.Slot);
        /// <summary>Hồi chiêu ở cấp hiện tại (chưa tính bị làm chậm).</summary>
        public float CurrentCooldown => PreviewNoCooldown ? 0f : BaseCooldown;
#if UNITY_EDITOR
        public bool PreviewNoCooldown { get; set; }
#else
        private const bool PreviewNoCooldown = false;
#endif
        protected virtual float BaseCooldown => _skill != null ? _skill.GetCooldown(_level) : 0f;
        public float CooldownRemaining => PreviewNoCooldown ? 0f : _cooldown.Remaining(Time.time);

        /// <summary>% KI so với bảng chung theo hệ (Kim 85 ở ô 1–2).</summary>
        protected virtual int KiCostPercent => 100;

        /// <summary>KI tốn ở cấp hiện tại.</summary>
        public long CurrentKiCost
        {
            get
            {
                if (_skill == null || _stats == null) return 0;
                long cost = _skill.GetKiCost(_level, _stats.Stats.MaxKi);
                return SkillCost.Adjust(cost, KiCostPercent);
            }
        }

        /// <summary>Cố định nguồn ngẫu nhiên (test).</summary>
        public void SetRandom(System.Random rng) => _rng = rng;

        /// <summary>Đặt cấp, bị kẹp theo trần cấp của giai đoạn đột phá hiện tại. Trả về cấp thực tế.</summary>
        public int SetLevel(int level)
        {
            int tier = _stats != null ? _stats.Stats.CapTier : 0;
            int max = _skill != null ? SkillLevelRules.MaxLevelFor(_skill.Slot, tier) : SkillLevelRules.MaxLevel;
            _level = Mathf.Clamp(level, 1, Mathf.Max(1, max));
            return _level;
        }

        private PlayerVariant _build;

        protected SkillHitResult ResolveHit(CharacterStats me, ElementDefinition element, Damageable target, SkillHitSpec spec, float bonusPercent = 0f)
        {
            int slot = _skill.Slot;
            float factor = _build ? _build.Factor() : 1f;
            // Dị biến không gieo hiệu ứng ngũ hành nhưng vẫn nhận hệ số vai trò của chủ.
            var origin = element ? element : CurrentElement;
            if (origin)
            {
                var rules = CombatTuning.Current;
                factor *= rules.Damage(origin.Type, CombatTuning.Stage(_unlocks));
                if (slot == 4 && origin.Type == ElementType.Hoa &&
                    ((target.TryGetComponent(out Enemies.EnemyController enemy) && (enemy.Healing || enemy.WindingUp)) ||
                     (target.TryGetComponent(out DomainSkill domain) && domain.Casting)))
                    factor *= rules.FireMultiplier;
            }
            spec.Percent *= factor;
            spec.Flat = (long)Math.Round(spec.Flat * (double)factor);
            if (_build)
            {
                if ((slot == 6 || slot == 7) && _build.Current && _build.Current.Type == VariantType.Loi)
                {
                    var c = _build.Current.Control;
                    spec.PiercePercent = c.PiercePercent;
                    spec.ShieldPower = c.ShieldPower;
                    spec.NonCritical = ElementOnHit.PercentOf(me.CongLuc, bonusPercent * factor * SkillLevelRules.DamageMultiplier(_level) * (100 + me.Bonus.DamagePercent) / 100f);
                }
            }
            StatusEffects waterTarget = null;
            if (slot == 3 && element && element.Type == ElementType.Thuy)
                target.TryGetComponent(out waterTarget);
            bool slowed = waterTarget && waterTarget.State.IsSlowed(Time.time);
            var result = SkillHit.Deal(me, element, target, spec, _rng);
            if (waterTarget && result.Dealt > 0)
            {
                if (waterTarget.IsBoss)
                {
                    if (target.TryGetComponent(out Enemies.EnemyController boss)) boss.ChillChannel();
                }
                else if (slowed) waterTarget.TryWaterLock();
            }
            if (_build && slot <= 2 && result.Dealt > 0) _build.GainMarks(true);
            return result;
        }

        protected virtual void Awake()
        {
            if (_body != null) _idleSprite = _body.sprite;
            _build = GetComponent<PlayerVariant>();
            _myStatus = GetComponent<StatusEffects>();
            _animator = GetComponent<PlayerAnimator>();
            _focus = GetComponent<PlayerFocus>();
            _buffs = GetComponent<CombatBuffs>();
        }

        protected virtual void Update()
        {
            if (_skill == null || _motor == null || _motor.Input == null) return;
            if (_motor.Input.ConsumeSkill(_skill.Slot)) TryCast();
        }

        private void LateUpdate()
        {
            if (_buffs == null) return;
            float extra = _buffs.CooldownSpeedMultiplier - 1f;
            if (extra > 0f) _cooldown.Advance(Time.deltaTime * extra);
        }

        protected float RangeMultiplier => SkillLevelRules.RangeMultiplier(_level);

        /// <summary>Gây <paramref name="percent"/>% Công Lực (số cấp 1) lên một mục tiêu, đã nhân cấp và buff sát thương.</summary>
        /// <param name="canProc">Cho gieo hiệu ứng hệ. Chiêu nhiều nhịp chỉ gieo một lần cho mỗi mục tiêu.</param>
        /// <param name="direct">Đòn trúng trực tiếp thì chuyển mục tiêu đang chọn sang con này.</param>
        protected SkillHitResult HitTarget(ElementDefinition element, int level, Damageable target, float percent, bool canProc, bool direct, int giapIgnorePercent = 0, float bonusPercent = 0f)
        {
            using var measurement = MeasureHit.Auto();
            CharacterStats me = _stats.Stats;
            var spec = new SkillHitSpec
            {
                Percent = percent * SkillLevelRules.DamageMultiplier(level) * (100 + me.Bonus.DamagePercent) / 100f,
                ProcBonus = SkillLevelRules.ProcChanceBonus(level),
                CanProc = canProc,
                GiapIgnorePercent = giapIgnorePercent,
            };
            SkillHitResult result = ResolveHit(me, element, target, spec, bonusPercent);
            if (direct) RaiseDirectHit(target);
            RaiseHit(target, result);
            return result;
        }

        /// <summary>Hồi <paramref name="percent"/>% HP tối đa cho phe mình. Đang Chảy máu thì chỉ hồi một nửa (Kim khắc Mộc).</summary>
        protected static void HealAlly(Damageable ally, float percent)
        {
            var status = ally.GetComponent<StatusEffects>();
            if (status != null && status.State.IsBleeding(Time.time)) percent *= 0.5f;
            long before = ally.Stats.Hp;
            ally.Stats.Heal(Math.Max(1, (long)Math.Round(ally.Stats.MaxHp * percent / 100.0)));
            long healed = ally.Stats.Hp - before;
            if (healed > 0) CombatText.Show(ally.transform.position + new Vector3(0f, 0.6f, 0f), "+" + healed, CombatText.Heal);
        }

        /// <summary>Quái đứng chồng lên mình, hơi lệch ra sau vẫn tính là phía trước (unit).</summary>
        private const float BehindTolerance = 0.5f;
        private static readonly List<Damageable> AimBuffer = new List<Damageable>();

        /// <summary>Mục tiêu ở phía trước và trong tầm: ưu tiên con đang chọn, không thì con gần nhất.</summary>
        protected Damageable FindAim(Vector2 from, float dir, float range)
        {
            if (Chosen != null)
                return SkillTargets.IsFoe(Chosen) && Vector2.Distance(transform.position, Chosen.transform.position) <= range ? Chosen : null;
            Damageable focused = _focus != null && _focus.Current != null ? _focus.Current.Damageable : null;
            Damageable best = null;
            float bestDistance = float.MaxValue;
            SkillTargets.InCircle(from, range, false, AimBuffer, source: this);
            foreach (Damageable d in AimBuffer)
            {
                Vector2 to = (Vector2)d.transform.position - from;
                if (to.x * dir < -BehindTolerance || to.magnitude > range) continue;
                if (d == focused) return d;
                if (to.magnitude >= bestDistance) continue;
                best = d;
                bestDistance = to.magnitude;
            }
            return best;
        }

        /// <summary>Hình chớp tại chỗ trúng, dùng hình đòn đánh của hệ (hình tạm).</summary>
        protected void SpawnImpact(ElementDefinition element, Vector2 at, float scale, int level)
        {
            if (element == null) return;
            if (_motor && _motor.LightFx) FrameFx.Burst("Skill_Impact", element.HitFrames, element.StrikeSprite, Color.white, at, scale * 0.75f, 21);
            else SkillLook.Impact("Skill_Impact", element.HitFrames, element.StrikeSprite, Color.white, at, scale * 0.75f, 21, level, element.Skill2Sprite, _motor && _motor.ReduceParticles);
        }

        /// <summary>Chớp nổ của hệ Dị Biến (chỉ khi đã có dải khung hình).</summary>
        protected void SpawnImpact(VariantDefinition variant, Vector2 at, float scale, int level)
        {
            if (variant == null) return;
            if (_motor && _motor.LightFx) FrameFx.Burst("Variant_Impact", variant.HitFrames, null, Color.white, at, scale, 21);
            else SkillLook.Impact("Variant_Impact", variant.HitFrames, null, Color.white, at, scale, 21, level, reduced: _motor && _motor.ReduceParticles);
        }

        // Hai nhịp ngắn: tia hội tụ cho đòn đánh, hai vệt dựng đứng cho khống chế.
        protected void CastFlare(VariantDefinition variant, bool control)
        {
            Sprite sprite = variant.HitFrames != null && variant.HitFrames.Length > 0 ? variant.HitFrames[0] : variant.AttackFx;
            if (sprite == null) return;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 at = transform.position;
                at += control ? Vector2.right * side * 0.46f : Vector2.right * (_motor.FacingRight ? 0.5f : -0.5f);
                var ray = FadeOut.Spawn("Variant_Flare", sprite, at, Color.white, 0.16f, 13);
                float size = SkillLook.Size(_level);
                ray.transform.localScale = new Vector3(1.12f * size / sprite.bounds.size.x, 0.19f * size / sprite.bounds.size.y, 1);
                ray.transform.rotation = Quaternion.Euler(0, 0, control ? 90 : 30 * side);
                if (control) Drift.Set(ray, Vector2.up * 4f);
            }
        }

        protected int DetailTier(int level) =>
            _motor && _motor.ReduceParticles ? 0 : Mathf.Min(2, SkillLook.Tier(level));

        protected static void ShowPulse(ElementDefinition element, Vector2 from, Vector2 to, int level, bool compact = false)
        {
            Vector2 delta = to - from;
            if (delta.sqrMagnitude < 0.02f || element.DashFrames == null || element.DashFrames.Length == 0 || element.DashFrames[0] == null) return;
            var trail = FadeOut.Spawn("Skill_Pulse", element.DashFrames[0], (from + to) / 2f, Color.white, compact ? 0.11f : 0.17f, 8);
            if (compact) SkillLook.Tone(trail);
            trail.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            trail.transform.localScale = new Vector3(delta.magnitude / trail.sprite.bounds.size.x, compact ? 0.43f * SkillLook.Compact(level) : 0.52f * SkillLook.Size(level) * (1f + 0.15f * SkillLook.Tier(level)), 1f);
            FrameFx.Attach(trail, element.DashFrames, 24f, true);
        }

        /// <summary>Kéo dài một hình từ điểm này tới điểm kia rồi mờ dần (tàn ảnh, dây leo, tia sét).</summary>
        protected static void SpawnLine(Sprite sprite, Vector2 from, Vector2 to, float duration, int level)
        {
            Vector2 d = to - from;
            if (sprite == null || d.sqrMagnitude < 0.01f) return;
            SpriteRenderer sr = FadeOut.Spawn("Skill_Line", sprite, (from + to) * 0.5f, Color.white, duration, 20);
            sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            sr.transform.localScale = new Vector3(d.magnitude / sprite.bounds.size.x, SkillLook.Size(level), 1f);
        }

        private float _nextNotice;

        /// <summary>Chữ nhỏ trên đầu nhân vật nói vì sao chiêu không ra, không hiện dồn dập khi giữ phím.</summary>
        protected void Notice(string text)
        {
            if (Time.time < _nextNotice) return;
            _nextNotice = Time.time + 0.8f;
            CombatText.Show(transform.position + new Vector3(0f, 0.9f, 0f), text, CombatText.Notice);
        }

        /// <summary>Ô đã mở, hết hồi chiêu và không bị khống chế (chưa kiểm KI).</summary>
        protected bool IsReady => Unlocked && CanAct && CooldownRemaining <= 0f;

        /// <summary>Không bị choáng, đóng băng hay tê liệt.</summary>
        protected bool CanAct => _myStatus == null || (_myStatus.CanAct && (_skill.Slot == 1 || !_myStatus.State.SkillsLocked(Time.time)));

        /// <summary>Kiểm mọi điều kiện, trừ KI và bắt đầu hồi chiêu. <paramref name="cooldown"/> = hồi chiêu thực tế.</summary>
        protected bool TryBegin(out float cooldown)
        {
            cooldown = 0f;
            if (_skill == null || _stats == null) return false;
            long cost = CurrentKiCost;
#if UNITY_EDITOR
            if (PreviewNoCooldown) _cooldown.Trigger(Time.time, 0f);
            if (_unlocks != null && _unlocks.FreePreviewKi) cost = 0;
#endif
            var result = SkillActivation.TryBegin(_stats.Stats, _cooldown, Time.time,
                Unlocked && CanAct, cost, CurrentCooldown, _skill.Slot,
                _myStatus != null ? _myStatus.AttackSpeedMultiplier : 1f,
                _buffs != null ? _buffs.AttackSpeedMultiplier : 1f, out cooldown);
            if (result == CastResult.NotEnoughKi) Notice("Không đủ KI");
            if (result != CastResult.Started) return false;
            if (_motor != null) _motor.KeepHovering();
            CastTarget = Chosen;
            if (CastTarget != null && _motor != null && _skill.Slot != 5 && _skill.Slot != 3 && _skill.Slot != 8)
                _motor.Face(CastTarget.transform.position.x >= transform.position.x);
            Used?.Invoke(this);
            return true;
        }

        /// <summary>Bỏ phần chiêu còn đang chạy (sang map khác: mục tiêu và hiệu ứng cũ không còn).</summary>
        public virtual void CancelRunning()
        {
            StopAllCoroutines();
            if (_poseRoutine != null) _body.sprite = _idleSprite;
            _poseRoutine = null;
            if (_body != null) _body.color = Color.white;
        }

        protected void ShowPose(Sprite pose)
        {
            if (_body == null || pose == null) return;
            if (_animator != null && _animator.Ready) return; // đã có animation thật nhiều khung
            if (_poseRoutine != null) StopCoroutine(_poseRoutine);
            _poseRoutine = StartCoroutine(PoseRoutine(pose));
        }

        // Danh sách thuộc riêng lần ra chiêu. Không dò lại vị trí hoặc lấy thêm người giữa các nhịp.
        protected IEnumerator RepeatOn(List<Damageable> targets, bool allies, float duration, float interval,
            Action<Damageable, int> apply, bool pooled = false)
        {
            try
            {
                if (interval <= 0f) yield break;
                float start = Time.time;
                int count = Mathf.RoundToInt(duration / interval);
                for (int tick = 1; tick <= count; tick++)
                {
                    while (Time.time - start < tick * interval - 0.001f)
                    {
                        if (targets.Count == 0) yield break;
                        yield return null;
                        targets.RemoveAll(allies ? LostAlly : LostFoe);
                    }
                    foreach (Damageable target in targets)
                        if ((allies ? !LostAlly(target) : !LostFoe(target)) && target.gameObject.scene == gameObject.scene) apply(target, tick);
                }
            }
            finally
            {
                if (pooled) UnityEngine.Pool.ListPool<Damageable>.Release(targets);
            }
        }

        private static bool LostAlly(Damageable target) => !SkillTargets.IsAlly(target) || !target.isActiveAndEnabled;
        private static bool LostFoe(Damageable target) => !SkillTargets.IsFoe(target) || !target.isActiveAndEnabled;

        protected void HealOverTime(List<Damageable> allies, ElementDefinition element, float duration, float interval, float percent, bool pooled = false)
        {
            StartCoroutine(RepeatOn(allies, true, duration, interval, (ally, tick) => HealTick(ally, element, percent, tick), pooled));
        }

        /// <summary>Một nhịp hồi máu, kèm chiếc lá bay lên.</summary>
        protected static void HealTick(Damageable ally, ElementDefinition element, float percent, int tick)
        {
            HealAlly(ally, percent);
            if (element.Skill2Sprite == null) return;
            var leaf = FadeOut.Spawn("Heal_Leaf", element.Skill2Sprite,
                ally.transform.position + Vector3.right * (tick % 2 == 0 ? 0.36f : -0.36f), Color.white, 0.42f, 12);
            leaf.transform.localScale = Vector3.one * 0.58f;
            leaf.transform.rotation = Quaternion.Euler(0, 0, tick % 2 == 0 ? 54f : 126f);
            Drift.Set(leaf, Vector2.up * 1.7f);
        }

        private IEnumerator PoseRoutine(Sprite pose)
        {
            _body.sprite = pose;
            yield return new WaitForSeconds(_poseDuration);
            _body.sprite = _idleSprite;
            _poseRoutine = null;
        }
    }
}
