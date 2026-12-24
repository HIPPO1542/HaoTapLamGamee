using UnityEngine;
using UnityEngine.Rendering;

namespace MaPhap.Player
{
    internal sealed class CharacterPartRenderer
    {
        private readonly SpriteRenderer _source;
        private readonly SortingGroup _group;
        private readonly SpriteRenderer[] _layers = new SpriteRenderer[5];
        private bool _previousVisibility;

        internal CharacterPartRenderer(SpriteRenderer source)
        {
            _source = source;
            _group = new GameObject("CharacterParts").AddComponent<SortingGroup>();
            _group.transform.SetParent(source.transform, false);
            _group.gameObject.SetActive(false);
            Add(PartSlot.leg, 0);
            Add(PartSlot.body, 1);
            Add(PartSlot.weapon, 4);
            Add(PartSlot.head, 2);
            Add(PartSlot.hair, 3);
        }

        private void Add(PartSlot slot, int order)
        {
            var layer = new GameObject(slot.ToString()).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(_group.transform, false);
            layer.sortingOrder = order;
            layer.sharedMaterial = _source.sharedMaterial;
            _layers[(int)slot] = layer;
        }

        internal void Draw(CharacterPart[] parts, PoseFrame frame, float scale, bool flip, bool melee,
            Sprite outfit)
        {
            if (!_group.gameObject.activeSelf)
            {
                _previousVisibility = _source.forceRenderingOff;
                _source.forceRenderingOff = true;
                _group.gameObject.SetActive(true);
            }
            _group.sortingLayerID = _source.sortingLayerID;
            _group.sortingOrder = _source.sortingOrder;
            _group.transform.localScale = Vector3.one / Mathf.Max(.01f, scale);
            for (int i = 0; i < _layers.Length; i++)
            {
                var layer = _layers[i];
                var slot = (PartSlot)i;
                layer.enabled = _source.enabled && !_previousVisibility && parts[i] != null &&
                    !(melee && slot == PartSlot.weapon) &&
                    (!outfit || slot is PartSlot.body or PartSlot.weapon);
                if (!layer.enabled) continue;

                layer.color = _source.color;
                layer.flipX = flip;
                if (outfit && slot == PartSlot.body)
                {
                    layer.sprite = outfit;
                    layer.transform.localPosition = Vector3.zero;
                    continue;
                }
                var crop = parts[i].pi[frame[slot]];
                layer.sprite = CharacterCatalog.Shared.SpriteFor(crop.id);
                // Integer offsets anchor the lower-left pixel edge. Sprite pivots are centered.
                Vector2 center = layer.sprite.rect.size * .5f;
                float x = crop.dx + center.x + frame.offsetX;
                float y = crop.dy + center.y + frame.offsetY;
                layer.transform.localPosition = new Vector3(flip ? -x : x, y, 0f) / 32f;
            }
        }

        internal void Hide()
        {
            if (!_group || !_group.gameObject.activeSelf) return;
            _group.gameObject.SetActive(false);
            if (_source) _source.forceRenderingOff = _previousVisibility;
        }

        internal void Dispose()
        {
            Hide();
            if (_group) Object.Destroy(_group.gameObject);
        }
    }
}
