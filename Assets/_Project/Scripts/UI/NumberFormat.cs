using System.Globalization;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.UI
{
    /// <summary>Định dạng số kiểu Việt Nam: 1234567 -> "1.234.567"; số lớn rút gọn "1,2 Tr", "3,5 Tỷ".</summary>
    [NoAutoStaticsCleanup]
    public static class NumberFormat
    {
        private static readonly NumberFormatInfo Vi = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalSeparator = ",",
        };

        public static string Full(long value) => value.ToString("#,0", Vi);

        public static string Short(long value)
        {
            long abs = value < 0 ? -value : value;
            if (abs >= 1_000_000_000L) return (value / 1_000_000_000.0).ToString("0.#", Vi) + " Tỷ";
            if (abs >= 1_000_000L) return (value / 1_000_000.0).ToString("0.#", Vi) + " Tr";
            return Full(value);
        }
    }
}
