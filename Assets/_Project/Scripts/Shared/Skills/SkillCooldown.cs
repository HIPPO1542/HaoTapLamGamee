namespace MaPhap.Skills
{
    /// <summary>Đếm hồi chiêu theo thời gian truyền vào (không phụ thuộc Time để test được).</summary>
    public class SkillCooldown
    {
        private float _readyAt = float.NegativeInfinity;

        public bool IsReady(float now) => now >= _readyAt;

        public float Remaining(float now) => now >= _readyAt ? 0f : _readyAt - now;

        /// <summary>Rút ngắn phần còn lại (Lĩnh Vực Không Gian tăng tốc hồi chiêu).</summary>
        public void Advance(float seconds) => _readyAt -= seconds;

        public void Trigger(float now, float duration) => _readyAt = now + duration;
    }
}
