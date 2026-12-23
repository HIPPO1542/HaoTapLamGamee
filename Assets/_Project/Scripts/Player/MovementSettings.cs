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
        [Tooltip("Giảm tốc khi thả phím lúc đứng trên đất. 0 = bằng gia tốc")] public float GroundBrake;
        [Tooltip("Quay đầu thì gia tốc nhân lên bấy nhiêu. Dưới 1 = không nhân")] public float TurnBoost;
        [Tooltip("Gia tốc ngang khi đang ở trên không (nhảy/rơi)")] public float AirAcceleration;
        [Tooltip("Vận tốc ban đầu khi nhảy")] public float JumpVelocity;
        [Tooltip("Hệ số trọng lực của Rigidbody2D khi không bay")] public float GravityScale;
        [Tooltip("Tốc độ rơi tối đa")] public float MaxFallSpeed;
        [Tooltip("Tốc độ bay tối đa")] public float FlySpeed;
        [Tooltip("Gia tốc khi bay")] public float FlyAcceleration;
        [Tooltip("Giảm tốc khi thả phím lúc đang bay: nhỏ thì lướt thêm một đoạn")] public float FlyBrake;
        [Tooltip("Vận tốc bật lên ngay khi cất cánh")] public float TakeoffVelocity;
        [Tooltip("Đang bay mà không bấm gì và không ra chiêu quá chừng này giây thì rơi xuống")] public float HoverTime;
        [Tooltip("Bay tốn bao nhiêu % KI tối đa mỗi giây (ít nhất 1 KI), trả trước từng giây")] public float FlyKiPercentPerSecond;

        [Min(1f), Tooltip("Nhân trọng lực khi đã qua đỉnh nhảy")] public float FallGravityMultiplier;
        [Min(0f), Tooltip("KI cố định mỗi giây. 0 dùng % KI tối đa ở trên")] public int KiDrainPerSecond;
        [Min(0f), Tooltip("Tầm lướt ô 3 (unit) trước thưởng tầm. 0 dùng tầm từng hệ")] public float DashDistance;

        public static MovementSettings Default => new MovementSettings
        {
            WalkSpeed = 5f,
            GroundAcceleration = 250f,
            GroundBrake = 350f,
            TurnBoost = 2f,
            AirAcceleration = 100f,
            JumpVelocity = 13f,
            GravityScale = 3.5f,
            FallGravityMultiplier = 1.25f,
            MaxFallSpeed = 20f,
            FlySpeed = 8f,
            FlyAcceleration = 100f,
            FlyBrake = 160f,
            TakeoffVelocity = 7f,
            HoverTime = 1f,
            FlyKiPercentPerSecond = 1f,
        };
    }
}
