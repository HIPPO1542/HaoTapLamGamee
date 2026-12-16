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
