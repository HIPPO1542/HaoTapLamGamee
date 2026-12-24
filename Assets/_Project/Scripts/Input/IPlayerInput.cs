using UnityEngine;

namespace MaPhap.Input
{
    /// <summary>Nguồn điều khiển nhân vật. Tách khỏi Input System để test và sau này nhận lệnh từ mạng/cảm ứng.</summary>
    public interface IPlayerInput
    {
        /// <summary>Hướng di chuyển, mỗi trục trong khoảng -1..1. Trục y chỉ dùng khi đang bay: lên/xuống.</summary>
        Vector2 Move { get; }

        /// <summary>Trả true một lần cho mỗi lần bấm nhảy. Bấm khi đang trên không = bay.</summary>
        bool ConsumeJump();
        bool HoldAltitude => false;

        /// <summary>Trả true một lần cho mỗi lần bấm Chiêu 1 (đấm/đá).</summary>
        bool ConsumeAttack();

        /// <summary>Trả true một lần cho mỗi lần bấm ô kỹ năng 2–8. Nguồn không hỗ trợ thì luôn false.</summary>
        bool ConsumeSkill(int slot) => false;
    }
}
