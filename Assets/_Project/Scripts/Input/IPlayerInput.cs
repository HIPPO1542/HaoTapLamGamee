using UnityEngine;

namespace MaPhap.Input
{
    /// <summary>Nguồn điều khiển nhân vật. Tách khỏi Input System để test và sau này nhận lệnh từ mạng/cảm ứng.</summary>
    public interface IPlayerInput
    {
        /// <summary>Hướng di chuyển, mỗi trục trong khoảng -1..1. Trục y dương (W/↑) cũng dùng để cất cánh bay.</summary>
        Vector2 Move { get; }

        /// <summary>Trả true một lần cho mỗi lần bấm nhảy.</summary>
        bool ConsumeJump();

        /// <summary>Trả true một lần cho mỗi lần bấm Chiêu 1 (đấm/đá).</summary>
        bool ConsumeAttack();
    }
}
