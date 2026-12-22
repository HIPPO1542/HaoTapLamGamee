using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.UI
{
    /// <summary>Số sát thương nổi lên ở chỗ trúng đòn: trắng = quái mất máu, vàng to = chí mạng, đỏ = nhân vật mất máu.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class DamageNumbers : MonoBehaviour
    {
        private static readonly Color Normal = Color.white;
        private static readonly Color Critical = new Color(1f, 0.82f, 0.2f);
        private static readonly Color Hurt = new Color(1f, 0.35f, 0.3f);

        private int _count;
        private const string OtherKey = "display.otherDamage";
        private static bool? _others;

        internal static bool ShowOthers
        {
            get => _others ??= PlayerPrefs.GetInt(OtherKey, 1) != 0;
            set
            {
                _others = value;
                PlayerPrefs.SetInt(OtherKey, value ? 1 : 0);
            }
        }

        private void OnEnable()
        {
            Damageable.DamageShown += Show;
            CombatText.Shown += ShowText;
        }

        private void OnDisable()
        {
            Damageable.DamageShown -= Show;
            CombatText.Shown -= ShowText;
        }

        private static void ShowText(Vector3 position, string text, Color color) => FloatingNumber.Spawn(position, text, color, 0.085f);

        private void Show(Damageable target, long dealt, bool critical, CharacterStats attacker)
        {
            if (!ShowOthers && attacker != null && PlayerMotor2D.Local != null &&
                attacker != PlayerMotor2D.Local.Stats && target.Stats != PlayerMotor2D.Local.Stats &&
                Damageable.Find(attacker)?.GetComponent<PlayerMotor2D>() != null) return;
            // Lệch xen kẽ cả ngang lẫn dọc để nhiều số cùng lúc không dính vào nhau.
            int lane = _count++ % 3;
            Spawn(target.transform.position + new Vector3((lane - 1) * 0.5f, 0.2f + lane * 0.3f, 0f), dealt, critical, target.GetComponent<PlayerMotor2D>() != null);
        }

        public static FloatingNumber Spawn(Vector3 position, long dealt, bool critical, bool onPlayer)
        {
            Color color = onPlayer ? Hurt : critical ? Critical : Normal;
            return FloatingNumber.Spawn(position, "-" + NumberFormat.Full(dealt) + (critical ? "!" : ""), color, critical ? 0.12f : 0.085f);
        }
    }
}
