using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Một hàng tư thế cho mỗi mẫu NPC. Mọi khung cùng kích thước và cùng điểm tựa.</summary>
    public sealed class NpcPoseBook : ScriptableObject
    {
        public const int Width = 144, Height = 128, Poses = 10;
        [SerializeField] private Sprite _sheet;
        [SerializeField] private Sprite[] _sources;
        private Sprite[][] _cache;

#if UNITY_EDITOR
        public void SetFrames(Sprite sheet,Sprite[] sources)
        {
            _sheet = sheet;
            _sources = sources;
            _cache = null;
        }
#endif

        internal Sprite[] Frames(Sprite source)
        {
            int row = System.Array.IndexOf(_sources,source);
            if (row < 0) return null;
            _cache ??= new Sprite[_sources.Length][];
            if (_cache[row] != null && _cache[row][0]) return _cache[row];
            var frames = _cache[row] = new Sprite[Poses];
            var pivot = source.pivot / source.rect.size;
            for (int i=0; i<frames.Length; i++)
            {
                Rect rect = new Rect(i*Width,(_sources.Length-1-row)*Height,Width,Height);
                frames[i] = Sprite.Create(_sheet.texture,rect,pivot,32,0,SpriteMeshType.FullRect);
                frames[i].name = source.name + "_Idle_" + i;
            }
            return frames;
        }

        private void OnDisable()
        {
            if (_cache == null) return;
            foreach (var frames in _cache)
                if (frames != null)
                    foreach (var frame in frames)
                        if (frame) Destroy(frame);
            _cache = null;
        }
    }
}
