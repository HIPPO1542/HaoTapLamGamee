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

        // Các tuyến dùng chung scene. Dời cả trần và mép camera khi đổi bề rộng.
        internal void ExtendRight(float right)
        {
            var bounds = transform.Find("MapBounds");
            var wall = bounds.Find("Wall_Right");
            float delta = right + 0.5f - wall.position.x;
            wall.position += Vector3.right * delta;
            var roof = bounds.Find("Ceiling").GetComponent<BoxCollider2D>();
            roof.transform.position += Vector3.right * (delta * 0.5f);
            roof.size += Vector2.right * delta;
            Camera.main.GetComponent<CameraFollow2D>().SetRightEdge(right);
        }

        private MapSpriteFilter _filter;
        internal MapDefinition Hidden { get; private set; }
        internal Vector2 CombatBounds { get; private set; }
        internal string RoomId { get; private set; }

        // Các cửa map ẩn nằm ở hai mép. Bảo vệ cả chiều cao để người đang bay cũng đáp an toàn.
        internal void PrepareRoom()
        {
            if (RoomId != null) return;
            var journey = FindAnyObjectByType<OriginJourney>();
            string key = journey ? journey.Here : gameObject.scene.name;
            RoomId = journey ? journey.LocationId : key;
            Hidden = HiddenMaps.Find(key);
            if (Hidden == null) return;
            if (journey && journey.Profile.Zone>1) RoomId += "/K"+journey.Profile.Zone;
            // Cùng địa điểm và tuyến dùng chung đồng hồ hồi sinh trong khu.
            float left = StartPosition.x, right = float.PositiveInfinity;
            foreach (var gate in FindObjectsByType<MapExit>())
            {
                if (gate.gameObject.scene != gameObject.scene) continue;
                float x = gate.ArrivePosition.x;
                if (x <= StartPosition.x + Hidden.safeRadius) left = Mathf.Max(left, x);
                else right = Mathf.Min(right, x);
            }
            CombatBounds = new Vector2(left + Hidden.safeRadius, right - Hidden.safeRadius);
        }

        internal bool SafeAt(float x) => x <= CombatBounds.x || x >= CombatBounds.y;

        private void OnDestroy() => _filter?.Dispose();

        private void Start()
        {
            // sceneLoaded đã dựng xong tuyến thật. Cũng chạy khi mở trực tiếp scene map trong Editor.
            string scene = gameObject.scene.name;
            var journey = FindAnyObjectByType<OriginJourney>();
            if (scene == "Map_Nha" || scene == "Map_Lang" || OriginRoute.IsField(scene))
            {
                gameObject.AddComponent<MapAmbience>().Build(journey);
            }
            gameObject.AddComponent<MapDepth>().Build(journey);
            if (journey && journey.Profile != null)
            {
                PrepareRoom();
                gameObject.AddComponent<BossHunt>().Setup(this, journey);
            }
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
