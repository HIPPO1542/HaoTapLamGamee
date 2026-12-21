using MaPhap.Core;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Thông tin của map, gắn ở gốc map trong scene.</summary>
    public class MapInfo : MonoBehaviour
    {
        [SerializeField] private string _displayName;
        [Tooltip("Vùng an toàn: không có quái")]
        [SerializeField] private bool _safeZone;
        [SerializeField] private Vector3 _startPosition;
        [Tooltip("Chân người thấp nhất và cao nhất khi đến nơi lúc đang bay (tâm nhân vật)")]
        [SerializeField] private Vector2 _heightRange = new Vector2(0.8f, 20f);

        public string DisplayName => _displayName;
        public bool SafeZone => _safeZone;
        public Vector3 StartPosition => _startPosition;
        public Vector2 HeightRange => _heightRange;

        private MapSpriteFilter _filter;

        private void OnDestroy() => _filter?.Dispose();

        private void Start()
        {
            // sceneLoaded đã dựng xong tuyến thật. Cũng chạy khi mở trực tiếp scene map trong Editor.
            string scene = gameObject.scene.name;
            if (scene == "Map_Nha" || scene == "Map_Lang" || OriginRoute.IsField(scene))
                gameObject.AddComponent<MapAmbience>().Build(FindAnyObjectByType<OriginJourney>());
            _filter = new MapSpriteFilter(gameObject);
        }

        /// <summary>Tool Editor gán.</summary>
        public void Setup(string displayName, bool safeZone, Vector3 start, Vector2 heightRange)
        {
            _displayName = displayName;
            _safeZone = safeZone;
            _startPosition = start;
            _heightRange = heightRange;
        }
    }
}
