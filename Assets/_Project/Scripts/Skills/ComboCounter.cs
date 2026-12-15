namespace MaPhap.Skills
{
    /// <summary>
    /// Chuỗi đòn: bấm trong cửa sổ nối (tính từ lúc hết hồi chiêu) thì sang đòn kế, quá thì về đòn 1.
    /// </summary>
    public class ComboCounter
    {
        private readonly int _length;
        private int _next;
        private float _windowEnd = float.NegativeInfinity;

        public ComboCounter(int length) { _length = length < 1 ? 1 : length; }

        /// <summary>Đòn sẽ ra nếu bấm lúc <paramref name="now"/> (0 = đòn 1).</summary>
        public int Peek(float now) => now > _windowEnd ? 0 : _next;

        /// <summary>Ra đòn: trả về chỉ số đòn và mở cửa sổ nối tới <paramref name="readyAt"/> + <paramref name="window"/>.</summary>
        public int Strike(float now, float readyAt, float window)
        {
            int step = Peek(now);
            _next = (step + 1) % _length;
            _windowEnd = readyAt + window;
            return step;
        }

        public void Reset()
        {
            _next = 0;
            _windowEnd = float.NegativeInfinity;
        }
    }
}