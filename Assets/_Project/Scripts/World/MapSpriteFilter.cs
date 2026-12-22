using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MaPhap.World
{
    /// <summary>Vật liệu cuộn dùng chung trong một map. Theo dõi khung atlas khi sprite đổi.</summary>
    internal sealed class MapSpriteFilter
    {
        private static readonly int Detail = Shader.PropertyToID("_Detail");
        private static readonly int Area = Shader.PropertyToID("_Area");
        private readonly List<(SpriteRenderer renderer, Material original)> _bound = new();
        private readonly MaterialPropertyBlock _block = new();
        private readonly UnityAction<SpriteRenderer> _onChange;
        private readonly Material _still;

        internal MapSpriteFilter(GameObject map)
        {
            _still = new Material(Resources.Load<Shader>("SceneBreeze")) { name = "Cảnh cuộn" };
            _still.EnableKeyword("STILL_SPRITE");
            _onChange = UpdateFrame;
            // M1, quái và các lớp nền có thể ở những gốc khác nhau sau khi chuyển cảnh.
            var images = new List<SpriteRenderer>();
            foreach (var root in map.scene.GetRootGameObjects())
            {
                if (!root.activeInHierarchy || root.TryGetComponent<Canvas>(out _)) continue;
                root.GetComponentsInChildren(false, images);
                foreach (var sr in images)
                {
                    var original = sr.sharedMaterial;
                    if (!sr.sprite || !original) continue;
                    // Giữ shader cây, mây và những hiệu ứng đã có vật liệu riêng.
                    if (original.shader.name is not ("Sprites/Default" or
                        "Universal Render Pipeline/2D/Sprite-Lit-Default" or
                        "Universal Render Pipeline/2D/Sprite-Unlit-Default")) continue;
                    _bound.Add((sr, original));
                    sr.sharedMaterial = _still;
                    if (sr.GetComponentInParent<Player.PlayerMotor2D>())
                    {
                        sr.GetPropertyBlock(_block);
                        _block.SetFloat(Detail, 1f);
                        sr.SetPropertyBlock(_block);
                    }
                    UpdateFrame(sr);
                    sr.RegisterSpriteChangeCallback(_onChange);
                }
            }
        }

        private void UpdateFrame(SpriteRenderer sr)
        {
            var sprite = sr.sprite;
            if (!sprite || sr.sharedMaterial != _still) return;
            var uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
            if (uv == new Vector4(0, 0, 1, 1) && !sr.HasPropertyBlock()) return;
            sr.GetPropertyBlock(_block);
            _block.SetVector(Area, new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y));
            sr.SetPropertyBlock(_block);
        }

        internal void Dispose()
        {
            // M1 còn sống qua cổng, trả lại material trước khi map kế tiếp nhận nhân vật.
            foreach (var (sr, original) in _bound)
            {
                if (!sr) continue;
                sr.UnregisterSpriteChangeCallback(_onChange);
                if (sr.sharedMaterial == _still) sr.sharedMaterial = original;
            }
            Object.Destroy(_still);
        }
    }
}
