using UnityEngine;

namespace MaPhap.Skills
{
    public enum Sfx
    {
        Swing = 0, Kick, HitLight, HitHeavy, Dash, Slash, ShieldUp, ShieldBlock, ShieldBreak, Hurt,
        CastKim, CastMoc, CastThuy, CastHoa, CastTho, Zap, Wind, Dark, Summon, Domain,
    }

    /// <summary>Cảm giác đòn đánh: rung, tia lửa, quái giật, âm thanh. Chỉ là hiển thị, không ảnh hưởng sát thương.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Cảm giác đòn đánh", fileName = "SkillFeedback")]
    public class SkillFeedbackConfig : ScriptableObject
    {
        [Header("Rung màn hình (unit, giây)")]
        [SerializeField] private float _lightShake = 0.04f;
        [SerializeField] private float _heavyShake = 0.14f;
        [SerializeField] private float _shakeDuration = 0.18f;
        [Header("Quái giật khi trúng đòn (unit)")]
        [SerializeField] private float _lightFlinch = 0.12f;
        [SerializeField] private float _heavyFlinch = 0.28f;
        [Header("Tia lửa")]
        [SerializeField] private int _lightSparks = 6;
        [SerializeField] private int _heavySparks = 14;
        [Header("Nhân vật chồm tới khi đánh, giật lùi khi bắn (unit)")]
        [SerializeField] private float _strikeLunge = 0.22f;
        [SerializeField] private float _finisherLunge = 0.38f;
        [SerializeField] private float _castRecoil = 0.14f;
        [Header("Âm thanh (tạm, thay được). Thứ tự theo enum Sfx")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.55f;
        [SerializeField] private AudioClip[] _clips = new AudioClip[0];

        public float LightShake => _lightShake;
        public float HeavyShake => _heavyShake;
        public float ShakeDuration => _shakeDuration;
        public float LightFlinch => _lightFlinch;
        public float HeavyFlinch => _heavyFlinch;
        public int LightSparks => _lightSparks;
        public int HeavySparks => _heavySparks;
        public float StrikeLunge => _strikeLunge;
        public float FinisherLunge => _finisherLunge;
        public float CastRecoil => _castRecoil;
        public float Volume => _volume;

        public AudioClip Clip(Sfx s) => (int)s < _clips.Length ? _clips[(int)s] : null;

        /// <summary>Tool Editor gán âm thanh.</summary>
        public void SetupClips(AudioClip[] clips) => _clips = clips;
    }
}
