using MaPhap.UI;
using UnityEngine;

namespace MaPhap.World
{
    public static class WorldLabel
    {
        public static Font Face => GameUiTheme.Bold;

        internal static void Apply(TextMesh mesh, Color color)
        {
            if (!mesh || mesh.GetComponent<NameplateShadow>()) return;
            mesh.font = Face;
            mesh.fontStyle = FontStyle.Normal;
            mesh.fontSize = GameUiTheme.WorldSize;
            mesh.color = color;
            mesh.GetComponent<MeshRenderer>().sharedMaterial = Face.material;
            if (Application.isPlaying) mesh.gameObject.AddComponent<NameplateShadow>().Bind(mesh);
        }

        // Các nhãn lưu sẵn trong map cũ và prefab địa hình không đi qua Create.
        internal static void ApplyMap(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            foreach (var mesh in root.GetComponentsInChildren<TextMesh>(true))
            {
                if (mesh.name == "Bóng chữ" || mesh.GetComponentInParent<FloatingNumber>(true)) continue;
                if (mesh.GetComponentInParent<Enemies.EnemyNameplate>(true)) continue;
                Apply(mesh,GameUiTheme.Gold);
            }
        }

        public static TextMesh Create(Transform parent, string text, Vector3 localPosition, Color color, int sortingOrder)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.characterSize = .06f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sortingOrder = sortingOrder;
            if (parent.TryGetComponent<FloatingNumber>(out _))
            {
                // Số nổi đã có lớp bóng riêng được tái sử dụng theo pool.
                mesh.font = Face;
                renderer.sharedMaterial = Face.material;
                mesh.fontSize = GameUiTheme.WorldSize;
                mesh.color = color;
            }
            else Apply(mesh, parent.TryGetComponent<Player.PlayerMotor2D>(out _) ? GameUiTheme.Ivory : GameUiTheme.Gold);
            return mesh;
        }
    }
}
