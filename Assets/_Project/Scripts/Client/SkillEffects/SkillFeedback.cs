using System;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Nghe mọi chiêu của nhân vật rồi thêm cảm giác: quái giật, tia lửa, chồm người, âm thanh.
    /// Không đụng tới sát thương, nên tắt component này thì trận đấu vẫn y nguyên.
    /// </summary>
    public class SkillFeedback : MonoBehaviour
    {
        private const float LungeDuration = 0.14f, BurstWindow = 0.15f, SoundGap = 0.05f;

        [SerializeField] private SkillFeedbackConfig _config;
        [SerializeField] private SpriteRenderer _visual;
        [Tooltip("Ô vuông trắng cho tia lửa (hình tạm)")]
        [SerializeField] private Sprite _pixel;

        private readonly List<(ActiveSkill skill, Action<Damageable, SkillHitResult> handler)> _hits =
            new List<(ActiveSkill, Action<Damageable, SkillHitResult>)>();
        private readonly Dictionary<ActiveSkill, float> _usedAt = new Dictionary<ActiveSkill, float>();
        private AudioSource[] _voices;
        private HitSpark _sparks;
        private int _voice;
        private ActiveSkill[] _skills;
        private MeleeStrikeSkill _melee;
        private PlayerMotor2D _motor;
        private PlayerElement _element;
        private PlayerVariant _variant;
        private PlayerDomain _domain;
        private Damageable _me;
        private float _nextSwing, _nextMeleeSpark;
        private float _lunge, _lungeTime = LungeDuration, _nextHitSound;

        /// <summary>Số lần đã phản hồi trúng đòn (test).</summary>
        public int HitCount { get; private set; }

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Setup(SkillFeedbackConfig config, SpriteRenderer visual, Sprite pixel)
        {
            _config = config;
            _visual = visual;
            _pixel = pixel;
        }

        private void Awake()
        {
            if (!TryGetComponent(out _sparks)) _sparks = gameObject.AddComponent<HitSpark>();
            _skills = GetComponents<ActiveSkill>();
            _melee = GetComponent<MeleeStrikeSkill>();
            _motor = GetComponent<PlayerMotor2D>();
            _element = GetComponent<PlayerElement>();
            _variant = GetComponent<PlayerVariant>();
            _domain = GetComponent<PlayerDomain>();
            _me = GetComponent<Damageable>();
            _voices = new AudioSource[6];
            for (int i = 0; i < _voices.Length; i++)
            {
                _voices[i] = gameObject.AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
                _voices[i].spatialBlend = 0f;
            }
        }

        private void OnEnable()
        {
            foreach (ActiveSkill s in _skills)
            {
                ActiveSkill skill = s;
                Action<Damageable, SkillHitResult> handler = (target, result) => OnHit(skill, target, result);
                s.Hit += handler;
                s.Used += OnUsed;
                _hits.Add((s, handler));
            }
            if (_melee != null) _melee.Struck += OnStruck;
            _me.Blocked += OnBlocked;
            _me.Damaged += OnHurt;
        }

        private void OnDisable()
        {
            foreach ((ActiveSkill skill, Action<Damageable, SkillHitResult> handler) in _hits)
            {
                skill.Hit -= handler;
                skill.Used -= OnUsed;
            }
            _hits.Clear();
            if (_melee != null) _melee.Struck -= OnStruck;
            _me.Blocked -= OnBlocked;
            _me.Damaged -= OnHurt;
        }

        private float Facing => _motor == null || _motor.FacingRight ? 1f : -1f;

        private Color ColorOf(int slot)
        {
            if (slot == 8 && _domain != null && _domain.Current != null) return _domain.Current.Color;
            if ((slot == 6 || slot == 7) && _variant != null && _variant.Current != null) return _variant.Current.Color;
            return _element != null && _element.Current != null ? _element.Current.EnergyColor : Color.white;
        }

        private Sfx CastSound(int slot)
        {
            if (slot == 3) return Sfx.Dash;
            if (slot == 5) return Sfx.ShieldUp;
            if (slot == 8) return Sfx.Domain;
            if (slot >= 6)
                return _variant == null || _variant.Current == null ? Sfx.Zap : _variant.Current.Type switch
                {
                    VariantType.Loi => Sfx.Zap, VariantType.Phong => Sfx.Wind, VariantType.AmAnh => Sfx.Dark, _ => Sfx.Summon,
                };
            return _element == null || _element.Current == null ? Sfx.CastKim : _element.Current.Type switch
            {
                ElementType.Kim => Sfx.CastKim, ElementType.Moc => Sfx.CastMoc, ElementType.Thuy => Sfx.CastThuy,
                ElementType.Hoa => Sfx.CastHoa, _ => Sfx.CastTho,
            };
        }

        private void OnUsed(ActiveSkill skill)
        {
            _usedAt[skill] = Time.time;
            int slot = skill.Definition.Slot;
            if (slot <= 1) return; // ô 1 phản hồi ở OnStruck, lúc đó mới biết là đấm, đá hay đòn kết
            Play(CastSound(slot), 1f);
            if (slot == 3 || slot == 4 || slot == 8) return; // Các chiêu có dấu hiệu riêng.
            _sparks.Emit(_pixel, (Vector2)transform.position + new Vector2(0f, 0.1f), 0f, ColorOf(slot), 3, 3f);
            if (slot == 2) Lunge(-_config.CastRecoil);
        }

        private void OnStruck(StrikeResult r)
        {
            if (Time.time < _nextSwing) return;
            _nextSwing = Time.time + MeleeStrikeSkill.FxInterval;
            bool finisher = r.Step >= 3;
            Lunge(finisher ? _config.FinisherLunge : _config.StrikeLunge);
            Play(r.Kick || finisher ? Sfx.Kick : Sfx.Swing, 0.6f);
        }

        private void OnHit(ActiveSkill skill, Damageable target, SkillHitResult result)
        {
            HitCount++;
            // Chỉ gộp tín hiệu phụ trên cùng một đích, không gộp đòn hoặc số sát thương.
            if (_motor && _motor.LightFx && !HitFlinch.AllowRemoteFlash(target)) return;
            int slot = skill.Definition.Slot;
            // Nhịp sát thương của vùng thì nhẹ, đòn chính và cú nổ đầu thì nặng.
            bool opening = _usedAt.TryGetValue(skill, out float at) && Time.time - at < BurstWindow;
            bool heavy = result.Critical || (slot == 1 ? _melee.LastStep >= 3 : slot <= 3 || opening);
            float dx = target.transform.position.x - transform.position.x;
            float dir = Mathf.Abs(dx) > 0.1f ? Mathf.Sign(dx) : Facing;
            Vector2 point = (Vector2)target.transform.position + new Vector2(-dir * 0.2f, 0.1f);
            if (slot != 1)
                _sparks.Emit(_pixel, point, dir, ColorOf(slot), heavy ? _config.HeavySparks : Mathf.Min(2, _config.LightSparks), heavy ? 5f : 3.5f);
            else if (Time.time >= _nextMeleeSpark && (!_motor || !_motor.LightFx))
            {
                // Một cụm tia cho cả cú đánh, kể cả khi trúng nhiều quái.
                _nextMeleeSpark = Time.time + MeleeStrikeSkill.FxInterval;
                int count = heavy ? Mathf.Min(2, _config.HeavySparks) : Mathf.Min(1, _config.LightSparks);
                _sparks.Emit(_pixel, point, dir, ColorOf(slot), count, heavy ? 3.2f : 2.4f, .06f);
            }
            HitFlinch.Play(target, dir, heavy ? _config.HeavyFlinch : _config.LightFlinch);
            if (Time.time < _nextHitSound) return; // trúng nhiều con một lúc thì chỉ kêu một tiếng
            _nextHitSound = Time.time + SoundGap;
            Play(heavy ? Sfx.HitHeavy : Sfx.HitLight, heavy ? 1f : slot == 1 ? 0.8f : 0.45f);
        }

        private void OnBlocked(long absorbed)
        {
            bool broken = _me.Stats.Shield <= 0;
            Play(broken ? Sfx.ShieldBreak : Sfx.ShieldBlock, 0.9f);
            _sparks.Emit(_pixel, (Vector2)transform.position + new Vector2(0f, 0.1f), 0f, ColorOf(5), broken ? 5 : 2, broken ? 5f : 3f, broken ? 0.16f : 0.11f);
            if (broken) CombatText.Show(transform.position + new Vector3(0f, 1.6f, 0f), "Vỡ khiên", CombatText.Notice);
        }

        private void OnHurt(long dealt, bool critical) => Play(Sfx.Hurt, 0.5f);

        /// <summary>Phát một tiếng, cao độ lệch nhẹ để đánh liên tục không bị đều đều.</summary>
        public void Play(Sfx sound, float volume)
        {
            AudioClip clip = _config != null ? _config.Clip(sound) : null;
            if (clip == null || _config.Volume <= 0f) return;
            if (_motor && _motor.ReduceParticles) volume *= 0.38f;
            _voice = (_voice + 1) % _voices.Length;
            _voices[_voice].pitch = 0.94f + 0.025f * _voice;
            _voices[_voice].PlayOneShot(clip, volume * _config.Volume);
        }

        private void Lunge(float forward)
        {
            _lunge = forward * Facing;
            _lungeTime = 0f;
        }

        private void LateUpdate()
        {
            if (_visual == null || _lungeTime >= LungeDuration) return;
            _lungeTime += Time.deltaTime;
            float t = Mathf.Clamp01(_lungeTime / LungeDuration);
            float k = t < 0.25f ? t / 0.25f : 1f - (t - 0.25f) / 0.75f; // ra nhanh, về chậm
            _visual.transform.localPosition = new Vector3(_lunge * k, 0f, 0f);
        }
    }
}
