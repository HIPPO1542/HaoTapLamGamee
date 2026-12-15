using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.World;
using UnityEngine;

namespace MaPhap.UI
{
    /// <summary>Số sát thương nổi lên ở chỗ trúng đòn: trắng = quái mất máu, vàng to = chí mạng, đỏ = nhân vật mất máu.</summary>
    public class DamageNumbers : MonoBehaviour
    {
        private static readonly Color Normal = Color.white;
        private static readonly Color Critical = new Color(1f, 0.82f, 0.2f);
        private static readonly Color Hurt = new Color(1f, 0.35f, 0.3f);

        private int _count;

        private void OnEnable() => Damageable.AnyDamaged += Show;
        private void OnDisable() => Damageable.AnyDamaged -= Show;

        private void Show(Damageable target, long dealt, bool critical)
        {
            // Lệch ngang xen kẽ để nhiều số cùng lúc không đè lên nhau.
            float x = (_count++ % 3 - 1) * 0.35f;
            Spawn(target.transform.position + new Vector3(x, 0.35f, 0f), dealt, critical, target.GetComponent<PlayerMotor2D>() != null);
        }

        public static FloatingNumber Spawn(Vector3 position, long dealt, bool critical, bool onPlayer)
        {
            var go = new GameObject("DamageNumber");
            go.transform.position = position;
            Color color = onPlayer ? Hurt : critical ? Critical : Normal;
            string text = "-" + NumberFormat.Full(dealt) + (critical ? "!" : "");
            // Bóng đen phía sau cho dễ đọc trên nền sáng.
            TextMesh shadow = WorldLabel.Create(go.transform, text, new Vector3(0.04f, -0.04f, 0f), Color.black, 40);
            TextMesh label = WorldLabel.Create(go.transform, text, Vector3.zero, color, 41);
            shadow.characterSize = label.characterSize = critical ? 0.12f : 0.085f;
            var number = go.AddComponent<FloatingNumber>();
            number.Setup(label, shadow);
            return number;
        }
    }
}
