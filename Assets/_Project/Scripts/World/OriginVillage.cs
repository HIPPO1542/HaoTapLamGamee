using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Placeholder;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.World
{
    public sealed class OriginVillage : MonoBehaviour
    {
        private OriginJourney _owner;
        private OriginProfile _p;
        private VillageLore _lore;
        private Damageable[] _posts;
        private TextMesh[] _counts;
        private Transform _marker, _float;
        private bool _open;
        public float PostX => _posts[Mathf.Max(0,_p.NextPost(_lore))].transform.position.x;
        public int IndexOf(Damageable target) => System.Array.IndexOf(_posts, target);

        public void Build(OriginJourney owner)
        {
            _owner = owner;
            _p = owner.Profile;
            _lore = owner.Lore;
            var el = owner.Data.Element(_p.Element);
            Color tint = Color.Lerp(Color.white, el.EnergyColor, 0.34f);
            var art = gameObject.AddComponent<OriginArt>();
            art.Paint(_p.Element, el.EnergyColor);
            float height = _p.Element == ElementType.Thuy ? 2.78f : 3.16f;
            OriginEffect.Create(transform, owner.Data.Landmark(_p.Element), 0.78f, true)
                .Play(new Vector3(30f, height, 0));
            foreach (var label in GetComponentsInChildren<TextMesh>(true))
                label.text = label.text switch
                {
                    "Thợ Rèn" => _lore.Smith + " • Rèn",
                    "Shop" => _lore.Shop + " • Tiệm",
                    "Thương Hội" => _lore.Courier + " • Bến",
                    "Đạo Sư" => _lore.Mentor + " • Đạo Sư",
                    "Trạm Dịch Chuyển (chưa mở)" => "Trạm Vân Môn",
                    _ => label.text
                };
            foreach (var sr in GetComponentsInChildren<SpriteRenderer>())
                if (sr.sprite != null && (sr.sprite.name.StartsWith("Nha_") || sr.sprite.name.StartsWith("Cay_") ||
                    sr.sprite.name.StartsWith("NPC_") || sr.sprite.name.StartsWith("LauSay"))) sr.color = tint;
            foreach (float x in new[] {-6.5f, 0.5f, 8.9f, 13f, 17.6f, 29.7f, 35f, 39f})
            {
                float baseY = x < 10 ? 0 : x < 20 ? 1.6f : 1.8f;
                Prop("Cờ quê", art.Banner, x, baseY + 3.55f, 0.82f, 3);
            }
            SpriteRenderer elder = Prop("Trưởng làng", owner.Data.Elder, 19.4f, 1.6f, 1, 5);
            elder.transform.position += Vector3.up * (1.6f - elder.bounds.min.y);
            elder.flipX = true;
            elder.color = tint;
            Label(_lore.Elder + " • Trưởng làng", 19.4f, 3.8f);
            Prop("Dấu tích", art.Relic, 22.8f, 0.96f, 0.86f, 4);
            _float = Prop("Vật chứng", art.Relic, 27.7f, 1.26f, 0.92f, 4).transform;
            if (_p.Element == ElementType.Moc) Prop("Van tưới", art.Cart, 31f, 2.2f, 0.72f, 3);
            if (_p.Element == ElementType.Tho) Prop("Xe hàng", art.Cart, 34.85f, 2.3f, 0.96f, 4);
            _marker = Prop("Điểm nhiệm vụ", el.Icon, 0, 0, 1, 31).transform;
            if (el.Icon != null) _marker.localScale = Vector3.one * (0.72f / el.Icon.bounds.size.x);
            _posts = new Damageable[_lore.Goals.Length];
            _counts = new TextMesh[_posts.Length];
            for (int i = 0; i < _posts.Length; i++) CreatePost(i);
        }

        private SpriteRenderer Prop(string id, Sprite sprite, float x, float y, float scale, int order)
        {
            var go = new GameObject(id);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(x, y, 0);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private TextMesh Label(string value, float x, float y)
        {
            var label = WorldLabel.Create(transform, value, Vector3.zero, new Color32(255,240,169,255), 25);
            label.transform.position = new Vector3(x,y,0);
            return label;
        }

        private void CreatePost(int i)
        {
            float x = _posts.Length == 1 ? 37f : 35.6f + 1.6f * i;
            var sr = Prop("Mộc nhân " + (i+1), _owner.Data.Dummy, x, 2.55f, 1, 5);
            var go = sr.gameObject;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.6f, 1.5f);
            var stats = go.AddComponent<CharacterStatsComponent>();
            var settings = StatSettings.Default;
            settings.BaseHp = _owner.Data.DummyHp;
            stats.Stats.ResetBase(settings);
            var target = go.AddComponent<Damageable>();
            target.Setup(stats, sr);
            target.GivesTinh = false;
            target.Friendly = false;
            target.Damaged += (_, _) => stats.Stats.RestoreAll();
            go.AddComponent<FocusTarget>().Setup("Mộc nhân " + (i+1), sr, col, 1.06f);
            _posts[i] = target;
            _counts[i] = Label("", x, 3.96f);
        }

        public bool Accepts(int index, bool chosen) => _p.Element switch
        {
            ElementType.Kim => chosen && index == 1,
            ElementType.Hoa => _open,
            ElementType.Tho => _owner.transform.position.x > 34.85f && _owner.transform.position.x < _posts[index].transform.position.x,
            _ => true
        };

        public string Progress
        {
            get
            {
                int i = _p.NextPost(_lore);
                if (i < 0) return "Luyện tập xong";
                return $"Cọc {i+1}   {_p.Hits[i]}/{_lore.Goals[i]}    •    {_lore.Training}";
            }
        }

        private void Update()
        {
            if (_owner == null || _posts == null) return;
            float t = Time.time;
            _open = Mathf.Repeat(t, 3.2f) < 2f;
            if (_p.Element == ElementType.Thuy)
            {
                _posts[0].transform.position = new Vector3(37f + Mathf.Clamp(Mathf.Sin(t * 1.4f)*2.3f,-1.6f,1.6f),2.55f);
                if (_p.Step == Lesson.Collect)
                    _float.position = new Vector3(22.8f + 4.9f * Mathf.Repeat(t * 0.25f,1), 0.8f);
                else _float.position = new Vector3(27.7f,1.26f);
            }
            for (int i=0;i<_posts.Length;i++)
            {
                bool needed = _p.Step == Lesson.Practice && _p.Hits[i] < _lore.Goals[i] &&
                    (_p.Element != ElementType.Tho || _p.NextPost(_lore) == i);
                bool fire = needed && _p.Element == ElementType.Hoa;
                _posts[i].Visual.color = fire ? (_open ? Color.green : Color.red) : needed ? Color.white : Color.gray;
                _counts[i].transform.position = _posts[i].transform.position + Vector3.up * 1.44f;
                _counts[i].text = fire ? (_open ? "MỞ" : "ĐÓNG") : needed ? $"{_p.Hits[i]}/{_lore.Goals[i]}" : "";
            }
            float x = _owner.ObjectiveX();
            float y = x < 0 || x == 40 ? 2 : x < 20 ? 4.58f : x < 28 ? 2.1f : 4.65f;
            _marker.position = new Vector3(x,y + Mathf.Sin(t*3)*0.1f,0);
        }
    }
}
