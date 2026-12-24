using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.UI
{
    /// <summary>Số sát thương nổi lên ở chỗ trúng đòn: đỏ khi mất máu, vàng khi chí mạng.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class DamageNumbers : MonoBehaviour
    {
        private static readonly Color Normal = GameUiTheme.Warning;
        private static readonly Color Critical = GameUiTheme.Gold;
        private static readonly Color Hurt = GameUiTheme.Warning;

        private CombatNumberBatch _batch;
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

        private void ShowText(Vector3 position, string text, Color color) => Display(position, text, color, 0.085f);

        private void Display(Vector3 at, string text, Color color, float size)
        {
            if (PlayerMotor2D.Crowded)
            {
                if (!_batch) _batch = new GameObject("CombatNumbers").AddComponent<CombatNumberBatch>();
                if (_batch.TryShow(at, text, color, size)) return;
            }
            FloatingNumber.Spawn(at, text, color, size);
        }

        private void Show(Damageable target, long dealt, bool critical, CharacterStats attacker)
        {
            if (!ShowOthers && attacker != null && PlayerMotor2D.Local != null &&
                attacker != PlayerMotor2D.Local.Stats && target.Stats != PlayerMotor2D.Local.Stats &&
                Damageable.Find(attacker)?.GetComponent<PlayerMotor2D>() != null) return;
            // Lệch xen kẽ cả ngang lẫn dọc để nhiều số cùng lúc không dính vào nhau.
            var at = target.transform.position + (Vector3)HudPresenter.DamageOffset(_count);
            _count=(_count+1)%12;
            var color = target.TryGetComponent<PlayerMotor2D>(out _) ? Hurt : critical ? Critical : Normal;
            Display(at, "-" + NumberFormat.Full(dealt) + (critical ? "!" : ""), color, critical ? 0.12f : 0.085f);
        }

        public static FloatingNumber Spawn(Vector3 position, long dealt, bool critical, bool onPlayer)
        {
            Color color = onPlayer ? Hurt : critical ? Critical : Normal;
            return FloatingNumber.Spawn(position, "-" + NumberFormat.Full(dealt) + (critical ? "!" : ""), color, critical ? 0.12f : 0.085f);
        }
    }
}
