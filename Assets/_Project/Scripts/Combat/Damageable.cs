using System;
using System.Collections;
using System.Collections.Generic;
using MaPhap.Stats;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Combat
{
    /// <summary>Vật có thể nhận đòn (M1, quái, cọc tập). Giáp được trừ trong CharacterStats.</summary>
    [NoAutoStaticsCleanup]
    public class Damageable : MonoBehaviour
    {
        [SerializeField] private CharacterStatsComponent _stats;
        [Tooltip("Sprite nháy màu khi trúng đòn (để trống thì không nháy)")]
        [SerializeField] private SpriteRenderer _flashRenderer;
        [SerializeField] private Color _flashColor = new Color(1f, 0.45f, 0.45f);
        [SerializeField] private float _flashDuration = 0.1f;
        [Tooltip("Bật cho quái: mỗi 1 HP bị đánh mất cho người đánh 1 Tinh Lực + 1 Tinh Năng. Nhân vật để tắt.")]
        [SerializeField] private bool _givesTinh;

        private static readonly Dictionary<CharacterStats, Damageable> ByStats = new();
        private static readonly List<Damageable> ActiveList = new List<Damageable>();

        [Tooltip("Phe người chơi: chiêu của người chơi không đánh trúng, chiêu hồi máu có tác dụng")]
        [SerializeField] private bool _friendly;

        private Coroutine _flash;

        internal Enemies.EnemyController GrowingBeast { get; set; }
        internal Enemies.EnemyController HiddenEnemy { get; set; }
        public CharacterStats Stats => _stats.Stats;
        public SpriteRenderer Visual => _flashRenderer;
        public bool Friendly { get => _friendly; set => _friendly = value; }
        public bool GivesTinh { get => _givesTinh; set => _givesTinh = value; }

        /// <summary>(sát thương thực nhận, có chí mạng không)</summary>
        public event Action<long, bool> Damaged;
        /// <summary>Khiên vừa đỡ bao nhiêu sát thương (khiên vỡ thì Stats.Shield = 0).</summary>
        public event Action<long> Blocked;
        /// <summary>(mục tiêu, HP thực mất, chí mạng) của mọi vật, cho số sát thương nổi.</summary>
        public static event Action<Damageable, long, bool> AnyDamaged;
        /// <summary>(người đánh, HP thực mất). Chỉ gọi khi biết người đánh, kể cả sát thương theo giây.</summary>
        internal static event Action<Damageable, long, bool, CharacterStats> DamageShown;
        public event Action<CharacterStats, long> HitBy;

        /// <summary>Tìm vật đang hoạt động mang bộ chỉ số này (quái cần vị trí của người vừa đánh mình).</summary>
        public static Damageable Find(CharacterStats stats)
        {
            return stats != null && ByStats.TryGetValue(stats, out var actor) ? actor : null;
        }

        /// <summary>Người phe mình còn sống gần nhất (quái chủ động tìm mục tiêu).</summary>
        public static Damageable NearestFriendly(Vector2 from, float range, Component source = null)
        {
            var scene = source ? source.gameObject.scene : UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            Damageable best = null;
            foreach (Damageable d in ActiveList)
            {
                if (!d._friendly || d.gameObject.scene != scene || d.Stats.IsDead) continue;
                float distance = Vector2.Distance(from, d.transform.position);
                if (distance > range) continue;
                best = d;
                range = distance;
            }
            return best;
        }

        private void OnEnable()
        {
            ActiveList.Add(this);
            if (_stats) ByStats[Stats] = this;
        }

        private void OnDisable()
        {
            ActiveList.Remove(this);
            if (_stats) ByStats.Remove(Stats);
        }

        public void Setup(CharacterStatsComponent stats, SpriteRenderer flashRenderer)
        {
            if (isActiveAndEnabled && _stats) ByStats.Remove(Stats);
            _stats = stats;
            if (isActiveAndEnabled && _stats) ByStats[Stats] = this;
            _flashRenderer = flashRenderer;
        }

        private void Awake()
        {
            if (_stats == null) _stats = GetComponent<CharacterStatsComponent>();
        }

        /// <summary>Nhận một đòn đã tính chí mạng. Trả về sát thương thực nhận sau Giáp.</summary>
        /// <param name="giapIgnorePercent">% Giáp bị bỏ qua (Kim xuyên giáp, đốt bỏ qua hết = 100).</param>
        /// <param name="attacker">Người gây sát thương, nhận TL/TN theo HP thực mất (kể cả sát thương theo giây).</param>
        /// <param name="counterPercent">% khắc hệ, nhân sau khi trừ Giáp.</param>
        public void DrainHealth(long amount, CharacterStats attacker)
        {
            if (GrowingBeast || HiddenEnemy && HiddenEnemy.Protected(Find(attacker))) return;
            long before = Stats.Hp;
            Stats.PayHp(amount);
            long lost = before - Stats.Hp;
            if (lost > 0 && attacker != null) HitBy?.Invoke(attacker, lost);
        }

        public long ReceiveHit(long rawDamage, bool critical, int giapIgnorePercent = 0, CharacterStats attacker = null, int counterPercent = 0, int piercePercent = 0, float shieldPower = 1f)
        {
            if (GrowingBeast && !GrowingBeast.CanHitYoung) return 0;
            if (HiddenEnemy && HiddenEnemy.Protected(Find(attacker))) return 0;
            if (TryGetComponent<World.ContractPet>(out var pet) && pet.enabled && Friendly) rawDamage=pet.Incoming(rawDamage);
            var source=attacker!=null?Find(attacker):null;
            World.ContractPet helper=null;
            if (source && source.Friendly && source.TryGetComponent(out helper) && helper.enabled)
                rawDamage=helper.Outgoing(this,rawDamage,critical);
            float factor = Skills.DomainField.DamageFactor(attacker);
            if (factor < 1f) rawDamage = (long)Math.Round(rawDamage * (double)factor);
            var status = GetComponent<StatusEffects>();
            if (status != null)
            {
                float incoming = status.IncomingFactor();
                if (incoming != 1f) rawDamage = (long)Math.Round(rawDamage * (double)incoming);
                if (critical) rawDamage = DamageCalculator.RoundUp(rawDamage * (double)status.CritTakenMultiplier);
                // Trúng độc giảm Giáp: gộp với phần xuyên giáp sẵn có.
                int poison = status.GiapReducePercent;
                if (poison > 0) giapIgnorePercent = 100 - (100 - giapIgnorePercent) * (100 - poison) / 100;
            }
            long shield = Stats.Shield;
            long dealt = Stats.TakeDamage(rawDamage, giapIgnorePercent, counterPercent, piercePercent, shieldPower);
            long absorbed = shield - Stats.Shield;
            if (absorbed > 0) CombatText.Show(transform.position + new Vector3(0f, 0.7f, 0f), "Đỡ " + absorbed, CombatText.Notice);
            if (absorbed > 0) Blocked?.Invoke(absorbed);
            var buffs = GetComponent<CombatBuffs>();
            if (buffs != null) buffs.OnHit(absorbed, dealt, attacker);
            if (dealt <= 0) return 0;
            if (_givesTinh && attacker != null)
            {
                attacker.GainTinh(dealt);
                if(helper && helper.enabled) helper.Gain(dealt,Stats.IsDead);
            }
            if (attacker != null) HitBy?.Invoke(attacker, dealt);
            if (_flashRenderer != null && isActiveAndEnabled)
            {
                if (_flash != null) StopCoroutine(_flash);
                _flash = StartCoroutine(Flash());
            }
            Damaged?.Invoke(dealt, critical);
            AnyDamaged?.Invoke(this, dealt, critical);
            DamageShown?.Invoke(this, dealt, critical, attacker);
            return dealt;
        }

        private IEnumerator Flash()
        {
            _flashRenderer.color = _flashColor;
            yield return new WaitForSeconds(_flashDuration);
            _flashRenderer.color = Color.white;
            _flash = null;
        }
    }
}
