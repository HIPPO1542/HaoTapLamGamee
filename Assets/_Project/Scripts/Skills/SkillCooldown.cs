namespace MaPhap.Skills
{
    /// <summary>Đếm hồi chiêu theo thời gian truyền vào (không phụ thuộc Time để test được).</summary>
    public class SkillCooldown
    {
        private float _readyAt = float.NegativeInfinity;

        public bool IsReady(float now) => now >= _readyAt;

        public float Remaining(float now) => now >= _readyAt ? 0f : _readyAt - now;

        public void Trigger(float now, float duration) => _readyAt = now + duration;
    }
}
