using System;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Thông số di chuyển (đơn vị: unit Unity, 1 unit = 32px).</summary>
    [Serializable]
    public struct MovementSettings
    {
        [Tooltip("Tốc độ đi tối đa (unit/giây)")] public float WalkSpeed;
        [Tooltip("Gia tốc khi đứng trên đất")] public float GroundAcceleration;
        [Tooltip("Gia tốc ngang khi đang ở trên không (nhảy/rơi)")] public float AirAcceleration;
        [Tooltip("Vận tốc ban đầu khi nhảy")] public float JumpVelocity;
        [Tooltip("Hệ số trọng lực của Rigidbody2D khi không bay")] public float GravityScale;
        [Tooltip("Tốc độ rơi tối đa")] public float MaxFallSpeed;
        [Tooltip("Tốc độ bay tối đa")] public float FlySpeed;
        [Tooltip("Gia tốc khi bay")] public float FlyAcceleration;
        [Tooltip("Đang bay mà không bấm gì và không ra chiêu quá chừng này giây thì rơi xuống")] public float HoverTime;
        [Tooltip("Bay tốn bao nhiêu % KI tối đa mỗi giây (ít nhất 1 KI), trả trước từng giây")] public float FlyKiPercentPerSecond;

        public static MovementSettings Default => new MovementSettings
        {
            WalkSpeed = 5f,
            GroundAcceleration = 60f,
            AirAcceleration = 30f,
            JumpVelocity = 12f,
            GravityScale = 3f,
            MaxFallSpeed = 20f,
            FlySpeed = 6f,
            FlyAcceleration = 30f,
            HoverTime = 1f,
            FlyKiPercentPerSecond = 1f,
        };
    }
}
