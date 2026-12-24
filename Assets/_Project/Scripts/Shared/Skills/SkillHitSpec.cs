namespace MaPhap.Skills
{
    /// <summary>Thông số một lần trúng đòn của kỹ năng.</summary>
    public struct SkillHitSpec
    {
        /// <summary>% Công Lực, đã nhân cấp và buff.</summary>
        public float Percent;
        /// <summary>Sát thương cộng thẳng trước dao động (Thổ ô 2: theo Giáp).</summary>
        public long Flat;
        /// <summary>Điểm % chí mạng cộng thêm cho riêng chiêu này.</summary>
        public int CritBonus;
        /// <summary>0 = dùng mặc định (×2).</summary>
        public float CritMultiplier;
        /// <summary>Điểm % cơ hội hiệu ứng cộng thêm (cấp kỹ năng, đòn kết).</summary>
        public int ProcBonus;
        /// <summary>Đòn này có được gieo hiệu ứng hệ không.</summary>
        public bool CanProc;
        /// <summary>% Giáp bị bỏ qua (100 = sát thương chuẩn).</summary>
        public int GiapIgnorePercent;
        public int PiercePercent;
        public float ShieldPower;
        public long NonCritical;
    }

    public readonly struct SkillHitResult
    {
        public readonly long Dealt;
        public readonly bool Critical;
        public readonly bool Proc;

        public SkillHitResult(long dealt, bool critical, bool proc)
        {
            Dealt = dealt;
            Critical = critical;
            Proc = proc;
        }
    }
}
