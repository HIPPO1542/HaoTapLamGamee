namespace MaPhap.Combat
{
    /// <summary>Vật có thể bị đẩy, kéo, khiêu khích, ngắt đòn (quái; sau này cả người chơi khác).</summary>
    public interface ICrowdControl
    {
        /// <summary>Đẩy ngang <paramref name="deltaX"/> unit trong <paramref name="duration"/> giây, dừng trước tường.</summary>
        void Push(float deltaX, float duration);
        /// <summary>Ép nhắm vào <paramref name="by"/> trong một lúc.</summary>
        void Taunt(Damageable by, float duration);
        /// <summary>Hủy đòn đang vung.</summary>
        void Interrupt();
        /// <summary>Nhốt trong khoảng <paramref name="centerX"/> ± <paramref name="radius"/>: đi lại bên trong được, không ra ngoài được.</summary>
        void Confine(float centerX, float radius, float duration);
    }
}
