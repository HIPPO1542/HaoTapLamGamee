using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Chữ nhỏ trong màn chơi.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class WorldLabel
    {
        private static Font _face;
        public static Font Face
        {
            get
            {
                if (_face) return _face;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                _face = Font.CreateDynamicFontFromOSFont(new[] { "Tahoma", "Segoe UI Symbol", "Arial" }, 18);
#endif
                if (!_face) _face = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _face;
            }
        }

        public static TextMesh Create(Transform parent, string text, Vector3 localPosition, Color color, int sortingOrder)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var mesh = go.AddComponent<TextMesh>();
            Font font = Face;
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
            if (parent.TryGetComponent<Player.PlayerMotor2D>(out _))
            {
                var shade = Object.Instantiate(mesh, mesh.transform, false);
                shade.name = "Bóng chữ";
                shade.transform.localPosition = new Vector3(0.025f,-0.035f,0);
                shade.color = new Color32(19,26,35,230);
                shade.GetComponent<MeshRenderer>().sortingOrder = sortingOrder-1;
            }
            return mesh;
        }
    }
}
