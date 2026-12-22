using System;
using UnityEngine;

namespace MaPhap.Player
{
    public enum PlayerAnim { Idle = 0, Run, Air, Fly, Punch, Kick, Finisher, Cast, Hurt, Hover, Rise }

    /// <summary>Bộ khung hình của một nhân vật. Thay nhân vật = thay asset này, code không biết tới file hình.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Bộ animation nhân vật", fileName = "PlayerAnimation")]
    public class PlayerAnimationSet : ScriptableObject
    {
        [Serializable]
        public class Clip
        {
            public PlayerAnim Anim;
            [Tooltip("Khung hình mỗi giây")] public float Fps = 10f;
            public Sprite[] Frames = new Sprite[0];
        }

        [SerializeField] private Clip[] _clips = new Clip[0];

        [SerializeField] private PlayerAnimationSet _outfit;
        [SerializeField] private bool _integratedFlightTrail;
        public bool IntegratedFlightTrail => _integratedFlightTrail;
        [SerializeField] private Clip[] _water = Array.Empty<Clip>();

        // Giữ bộ gốc làm dự phòng khi tháo trang phục hoặc dựng lại bản đồ.
        public PlayerAnimationSet Equipped => _outfit != null ? _outfit : this;

        public Clip Water(PlayerAnim anim, int slot)
        {
            // Đấm, đá và đòn kết cùng dùng ô 1. Bốn chiêu còn lại dùng dáng Cast.
            int index = slot == 1 ? anim switch
            {
                PlayerAnim.Punch => 0, PlayerAnim.Kick => 1, PlayerAnim.Finisher => 2, _ => -1
            } : slot + 1;
            if (slot < 1 || slot > 5 || index < 0 || index >= _water.Length) return null;
            var clip = _water[index];
            return clip != null && clip.Anim == anim && clip.Frames.Length > 0 ? clip : null;
        }

        /// <summary>Null khi chưa có hình cho động tác này.</summary>
        public Clip Get(PlayerAnim anim)
        {
            foreach (Clip c in _clips)
                if (c.Anim == anim && c.Frames.Length > 0 && c.Frames[0] != null) return c;
            return null;
        }

        /// <summary>Tool Editor gán khung hình.</summary>
        public void Setup(Clip[] clips) => _clips = clips;
    }
}
