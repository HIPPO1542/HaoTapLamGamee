using UnityEngine;

namespace MaPhap.Skills
{
    public enum Sfx
    {
        Swing = 0, Kick, HitLight, HitHeavy, Dash, Slash, ShieldUp, ShieldBlock, ShieldBreak, Hurt,
        CastKim, CastMoc, CastThuy, CastHoa, CastTho, Zap, Wind, Dark, Summon, Domain,
    }

    /// <summary>Cảm giác đòn đánh: tia lửa, quái giật, âm thanh. Chỉ là hiển thị, không ảnh hưởng sát thương.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Cảm giác đòn đánh", fileName = "SkillFeedback")]
    public class SkillFeedbackConfig : ScriptableObject
    {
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
        [Tooltip("Đang tắt theo yêu cầu của Hào (15/12). Bỏ chọn để bật lại")]
        [SerializeField] private bool _muted = true;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.55f;
        [SerializeField] private AudioClip[] _clips = new AudioClip[0];

        public float LightFlinch => _lightFlinch;
        public float HeavyFlinch => _heavyFlinch;
        public int LightSparks => _lightSparks;
        public int HeavySparks => _heavySparks;
        public float StrikeLunge => _strikeLunge;
        public float FinisherLunge => _finisherLunge;
        public float CastRecoil => _castRecoil;
        public float Volume => _muted ? 0f : _volume;

        public AudioClip Clip(Sfx s) => (int)s < _clips.Length ? _clips[(int)s] : null;

        /// <summary>Tool Editor gán âm thanh.</summary>
        public void SetupClips(AudioClip[] clips) => _clips = clips;
    }
}
