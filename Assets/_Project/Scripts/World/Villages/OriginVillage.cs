using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;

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
        public VillageLayout Layout { get; private set; }
        private bool _open;
        public float PostX => _posts[Mathf.Max(0,_p.NextPost(_lore))].transform.position.x;
        public int IndexOf(Damageable target) => System.Array.IndexOf(_posts, target);

        public void Build(OriginJourney owner)
        {
            _owner = owner;
            _p = owner.Profile;
            _lore = owner.Lore;
            Layout = VillageLayout.For(_p.Local);
            gameObject.AddComponent<VillageStage>().Build(owner,Layout);
            if (_p.Local == ElementType.Thuy)
            {
                var art=gameObject.AddComponent<MaPhap.Placeholder.OriginArt>();
                art.Paint(_p.Local,owner.Data.Element(_p.Local).EnergyColor);
                _float=Prop("Phao",art.Relic,Layout.First,0,0.48f,3).transform;
            }
            _marker = Label("▼",0,0).transform;
            _marker.GetComponent<TextMesh>().characterSize=0.1f;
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
            float x = Layout.Post(i,_posts.Length);
            var sr = Prop("Mộc nhân " + (i+1), _owner.Data.Dummy, x, Layout.Height(x)+0.75f, 1, 5);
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
            ElementType.Tho => _owner.transform.position.x > Layout.Cart && _owner.transform.position.x < _posts[index].transform.position.x,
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
            if (_p.Local == ElementType.Thuy)
            {
                float moving = Layout.Yard + Mathf.Clamp(Mathf.Sin(t*1.4f)*2.3f,-1.6f,1.6f);
                _posts[0].transform.position = new Vector3(moving,Layout.Height(moving)+0.75f);
                _float.gameObject.SetActive(_p.Step == Lesson.Collect);
                float buoy = Mathf.Lerp(Layout.First,Layout.Second,Mathf.Repeat(t*0.25f,1));
                _float.position = new Vector3(buoy,-0.57f+0.04f*Mathf.Sin(4*t));
            }
            for (int i=0;i<_posts.Length;i++)
            {
                bool needed = _p.Step == Lesson.Practice && _p.Hits[i] < _lore.Goals[i] &&
                    (_p.Element != ElementType.Tho || _p.NextPost(_lore) == i);
                bool fire = needed && _p.Element == ElementType.Hoa;
                _posts[i].Visual.color = fire && !_open ? new Color(0.8f,0.45f,0.4f) : Color.white;
                _counts[i].transform.position = _posts[i].transform.position + Vector3.up * 1.44f;
                _counts[i].text = fire ? (_open ? "MỞ" : "ĐÓNG") : needed ? $"{_p.Hits[i]}/{_lore.Goals[i]}" : "";
            }
            float x = _owner.ObjectiveX();
            _marker.gameObject.SetActive(_p.Step != Lesson.Complete || _owner.MarkVillage);
            float y = Layout.Height(x) + (_p.Step == Lesson.Practice ? 2.9f : 2.66f);
            _marker.position = new Vector3(x,y + Mathf.Sin(t*3)*0.1f,0);
        }
    }
}
