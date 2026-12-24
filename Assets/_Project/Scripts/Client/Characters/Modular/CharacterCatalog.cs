using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MaPhap.Player
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class CharacterCatalog
    {
        private static CharacterCatalog _shared;
        public static CharacterCatalog Shared => _shared ??= new CharacterCatalog();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache() => _shared = null;

        private readonly Dictionary<int, Sprite> _sprites = new();
        private readonly Dictionary<int, CharacterPart> _parts = new();
        private readonly Dictionary<string, Sprite> _icons = new(StringComparer.Ordinal);
        private readonly Dictionary<string, CharacterItem> _codes = new(StringComparer.Ordinal);
        private readonly Dictionary<int, CharacterItem> _items = new();
        private readonly Dictionary<CharPose, PoseClip> _clips = new();
        private readonly Dictionary<int, CharacterPart[]> _costumes = new();
        private readonly PartIndices _defaults;

        private static T Read<T>(string name)
        {
            var json = Resources.Load<TextAsset>("data/" + name);
            if (!json) throw new InvalidDataException($"Missing {name}.json");
            return JsonUtility.FromJson<T>(json.text);
        }

        private CharacterCatalog()
        {
            var list = Read<PartList>("parts");
            _defaults = list.defaults;
            foreach (var clip in Read<CharPoseTable>("CharPoseTable").poses)
            {
                if (!(clip.fps > 0) || clip.frames == null || clip.frames.Length == 0)
                    throw new InvalidDataException($"Empty clip {clip.state}");
                _clips.Add(Enum.Parse<CharPose>(clip.state), clip);
            }
            foreach (CharPose pose in Enum.GetValues(typeof(CharPose)))
                if (!_clips.ContainsKey(pose)) throw new InvalidDataException($"Missing pose {pose}");

            foreach (var part in list.parts)
            {
                var slot = Enum.Parse<PartSlot>(part.type);
                if (part.partId < 0 || part.pi == null || part.pi.Length == 0)
                    throw new InvalidDataException($"Empty part {part.partId}");
                foreach (var clip in _clips.Values)
                    foreach (var frame in clip.frames)
                        if ((uint)frame[slot] >= part.pi.Length)
                            throw new InvalidDataException($"Part {part.partId} lacks frame {frame[slot]} in {clip.state}");
                _parts.Add(part.partId, part);
            }
            foreach (PartSlot slot in Enum.GetValues(typeof(PartSlot)))
            {
                if (_defaults[slot] < 0 && (slot == PartSlot.hair || slot == PartSlot.weapon)) continue;
                if (Default(slot)?.type != slot.ToString()) throw new InvalidDataException($"Invalid default {slot}");
            }
            foreach (var costume in list.costumes ?? Array.Empty<Costume>())
            {
                if (costume.partId < 0 || costume.parts == null || costume.parts.Length == 0)
                    throw new InvalidDataException($"Invalid costume {costume.partId}");
                var layers = new CharacterPart[5];
                foreach (int id in costume.parts)
                {
                    if (!_parts.TryGetValue(id, out var part))
                        throw new InvalidDataException($"Missing costume part {id}");
                    int index = (int)Enum.Parse<PartSlot>(part.type);
                    if (layers[index] != null) throw new InvalidDataException($"Duplicate costume layer {part.type}");
                    layers[index] = part;
                }
                _costumes.Add(costume.partId, layers);
            }
            Register("items");
            Register("items_full_catalog");
        }

        private void Register(string resource)
        {
            foreach (var item in Read<ItemList>(resource).items)
            {
                _items.Add(item.id, item);
                _codes.Add(item.code, item);
            }
        }

        public CharacterItem Item(string code) => code == null ? null : _codes.GetValueOrDefault(code);

        public Sprite Icon(CharacterItem item, Sprite fallback = null)
        {
            string path = item?.iconPath;
            if (string.IsNullOrWhiteSpace(path)) return fallback;
            if (!_icons.TryGetValue(path, out var sprite) || (sprite == null && !ReferenceEquals(sprite, null)))
            {
                string key = path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                    ? path.Substring(0, path.Length - 4) : path;
                sprite = Resources.Load<Sprite>(key);
                _icons[path] = sprite;
            }
            return sprite ? sprite : fallback;
        }

        public Sprite SpriteFor(int id)
        {
            if (_sprites.TryGetValue(id, out var cached) && cached) return cached;
            var sprite = Resources.Load<Sprite>("assets/parts/" + id);
            if (!sprite) throw new InvalidDataException($"Missing character sprite {id}.png");
            sprite.texture.filterMode = FilterMode.Point;
            return _sprites[id] = sprite;
        }

        internal PoseClip Clip(CharPose pose) => _clips[pose];
        internal CharacterPart Default(PartSlot slot) => _parts.GetValueOrDefault(_defaults[slot]);
        public CharacterItem Item(int id) => _items.GetValueOrDefault(id);

        internal CharacterPart[] ResolveCostume(int id)
        {
            var item = Item(id);
            return item?.slot == "costume" ? _costumes.GetValueOrDefault(item.partId) : null;
        }

        internal CharacterPart Resolve(int id)
        {
            var item = Item(id);
            if (item == null || !_parts.TryGetValue(item.partId, out var part)) return null;
            // Hair accessories use the head equipment category but keep a separate visual layer.
            return part.type == item.slot || (item.slot == "head" && part.type == "hair") ? part : null;
        }
    }
}
