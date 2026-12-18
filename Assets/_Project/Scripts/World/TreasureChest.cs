using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Rương Vàng ở ngõ cụt: đứng gần bấm E, mỗi lần chơi mở được một lần.</summary>
    [NoAutoStaticsCleanup]
    public class TreasureChest : MonoBehaviour
    {
        private const float Reach = 1.6f;
        private static readonly List<TreasureChest> ActiveList = new List<TreasureChest>();

        [SerializeField] private long _gold; // SỐ TẠM, chờ Hào chốt
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Sprite _opened;
        [SerializeField] private TextMesh _label;

        public bool Opened { get; private set; }
        public long Gold => _gold;
        private string _key;

        /// <summary>Tool Editor gán.</summary>
        public void Setup(long gold, SpriteRenderer visual, Sprite opened, TextMesh label)
        {
            _gold = gold;
            _visual = visual;
            _opened = opened;
            _label = label;
        }

        private void Start()
        {
            _key = MapMemory.Location(gameObject) + "/" + name;
            if (MapMemory.IsOpened(_key)) ShowOpened();
        }

        private void OnEnable() => ActiveList.Add(this);
        private void OnDisable() => ActiveList.Remove(this);

        /// <summary>Mở rương trong tầm tay. Trả về số Vàng nhận được.</summary>
        public static long OpenNear(Vector2 position)
        {
            foreach (TreasureChest c in ActiveList)
                if (c._key != null && !c.Opened && Vector2.Distance(position, c.transform.position) <= Reach) return c.Open();
            return 0;
        }

        private long Open()
        {
            MapMemory.MarkOpened(_key);
            ShowOpened();
            return _gold;
        }

        private void ShowOpened()
        {
            Opened = true;
            if (_visual != null && _opened != null) _visual.sprite = _opened;
            if (_label != null) _label.gameObject.SetActive(false);
        }
    }
}
