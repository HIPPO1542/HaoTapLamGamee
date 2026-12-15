using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Chữ nhỏ trong màn chơi (tên quái, số Vàng). Dùng tạm font có sẵn của Unity.</summary>
    public static class WorldLabel
    {
        public static TextMesh Create(Transform parent, string text, Vector3 localPosition, Color color, int sortingOrder)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var mesh = go.AddComponent<TextMesh>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.font = font;
            mesh.text = text;
            mesh.fontSize = 48;
            mesh.characterSize = 0.06f;
            mesh.fontStyle = FontStyle.Bold;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = font.material;
            mr.sortingOrder = sortingOrder;
            return mesh;
        }
    }
}
