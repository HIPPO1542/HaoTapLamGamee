using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Phần nhìn của Lĩnh Vực: nền tối nhẹ khi vận, vật chủ ở sau lưng,
    /// hai mốc báo phạm vi. Chỉ là hình.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class DomainStage : MonoBehaviour
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureDomain = new Unity.Profiling.ProfilerMarker("MaPhap.Domain");
        // Nền trời, núi, đồi nằm dưới -80; đất ở 0; người và quái từ 5 trở lên.
        private const int DarkOrder = -10, CoreOrder = -3;
        private static readonly Core.ScenePool<DomainStage> Pool = new(12);
        private readonly System.Collections.Generic.List<StagedFx> _children = new(12);
        private Material _slope;
        internal DomainContour Floor { get; private set; }
        private void OnDestroy() { if (_slope) Destroy(_slope); }
        private const float Shade = 0.16f, FadeTime = 0.25f;

        private Transform _camera;
        private SpriteRenderer _dark;
        private StagedFx _core;
        private Color _tint;
        private float _level, _goal, _darkSpeed, _until = float.MaxValue;
        private bool _closing, _compact;
        private Sprite _mote;
        private int _sequence;
        private float _radius, _moteEvery, _nextMote;

        /// <summary>Bắt đầu vận: trời tối dần trong <paramref name="castTime"/> giây.</summary>
        public static DomainStage Begin(Sprite white, Color color, float castTime, bool compact = false)
        {
            var stage = Pool.Rent("Skill8_Stage");
            stage._closing = false;
            stage._until = float.MaxValue;
            stage._level = stage._nextMote = 0f;
            stage._mote = null;
            stage._core = null;
            stage._camera = Camera.main != null ? Camera.main.transform : null;
            stage._tint = Color.Lerp(new Color(0.02f, 0.01f, 0.06f), color, 0.14f);
            stage._compact = compact;
            // Không chồng nhiều lớp phủ toàn màn hình khi đồng đội cùng vận chiêu.
            if (!compact && !stage._dark) stage._dark = stage.Sheet("Dark", white, DarkOrder);
            if (stage._dark)
            {
                stage._dark.sprite = white;
                stage._dark.enabled = !compact;
            }
            stage._goal = Shade;
            stage._darkSpeed = stage._goal / Mathf.Max(0.05f, castTime);
            stage.Paint();
            return stage;
        }

        private SpriteRenderer Sheet(string name, Sprite white, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = white;
            sr.sortingOrder = order;
            if (white != null) sr.transform.localScale = new Vector3(60f / white.bounds.size.x, 40f / white.bounds.size.y, 1f);
            return sr;
        }

        /// <summary>Mở Lĩnh Vực: vật chủ và hai mép phạm vi.</summary>
        public void Open(Vector2 center, float radius, float duration, Sprite[] core, Sprite[] edge, Sprite[] spirit, int level, bool flip = false)
        {
            using var measurement = MeasureDomain.Auto();
            _level = _goal;
            _until = Time.time + duration;
            if (Floor == null) Floor = new DomainContour(center, radius);
            else Floor.Sample(center, radius);
            Vector2 ground = Floor.At(0);
            if (core != null && core.Length > 0)
            {
                float width = radius * 2f / core[0].bounds.size.x;
                _core = StagedFx.Spawn("Skill8_Core", core, ground, 1f, CoreOrder, 5f,
                    0, core.Length - 1, duration, widthScale: width);
                if (_core != null)
                {
                    _core.Sustain(_compact ? 0.48f : 0.69f);
                    Floor.Fit(_core.GetComponent<SpriteRenderer>(), ref _slope);
                    _core.transform.SetParent(transform, true);
                }
            }
            // Cấp 5 trở lên: linh thể của Lĩnh Vực đứng sau lưng người vận tới khi vùng tắt,
            // lệch về phía sau để không đè lên vật chủ ở giữa vùng.
            float spiritSize = SkillLook.SpiritSize(level) * 1.02f;
            Vector2 behind = Floor.At((flip ? 1f : -1f) * Mathf.Min(3.2f, radius * 0.55f));
            if (!_compact && spiritSize > 0f && spirit != null && spirit.Length >= 4)
            {
                StagedFx giant = StagedFx.Spawn("Skill8_Spirit", spirit, behind, spiritSize, -2, 5f, 2, 3, duration, 0f, flip);
                if (giant != null) giant.Sustain(0.68f).transform.SetParent(transform, true);
            }
            if (edge == null || edge.Length == 0 || edge[0] == null) return;
            // Hai mốc biên cho người chơi biết vị trí an toàn, giữa sân để trống.
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 at = Floor.At(side * radius);
                StagedFx marker = StagedFx.Spawn("Skill8_Edge", edge, at, SkillLook.Size(level), -1,
                    9f, 0, edge.Length - 1, duration, 0f, side < 0);
                if (marker != null) marker.Sustain(0.96f).transform.SetParent(transform, true);
                // Mỗi bậc thêm một cặp cột năng lượng phía trong, thấp dần vào giữa.
                for (int i = 0; !_compact && i < SkillLook.Tier(level); i++)
                {
                    Vector2 inner = Floor.At(side * radius * (0.78f - 0.2f * i));
                    StagedFx pillar = StagedFx.Spawn("Skill8_Pillar", edge, inner, SkillLook.Size(level) * (0.54f - 0.1f * i), -1,
                        9f, 0, edge.Length - 1, duration, 0.1f * (i + 1), side < 0);
                    if (pillar != null) pillar.Sustain(0.46f).transform.SetParent(transform, true);
                }
            }
            _mote = !_compact && SkillLook.Tier(level) >= 2 ? edge[0] : null;
            _moteEvery = SkillLook.Tier(level) >= 3 ? 0.26f : 0.32f;
            _radius = radius;
        }

        /// <summary>Đóng sớm (bị ngắt, hết giờ).</summary>
        public void Close()
        {
            if (_closing) return;
            _closing = true;
            _goal = 0f;
            _darkSpeed = Shade / FadeTime;
            GetComponentsInChildren(false, _children);
            foreach (StagedFx fx in _children) fx.End();
            _children.Clear();
        }

        private void LateUpdate()
        {
            if (Time.time >= _until) Close();
            if (_mote != null && !_closing && Time.time >= _nextMote)
            {
                // Cấp 5 trở lên: tia sáng nhỏ bay lên khắp vùng.
                _nextMote = Time.time + _moteEvery;
                Vector2 at = Floor.At((Mathf.Repeat(++_sequence * 0.618034f, 1f) * 2f - 1f) * _radius);
                SpriteRenderer ray = FadeOut.Spawn("Skill8_Mote", _mote, at, new Color(1f, 1f, 1f, 0.8f), 0.7f, -1);
                ray.transform.localScale = Vector3.one * (0.25f + _sequence % 5 * 0.05f);
                Drift.Set(ray, Vector2.up * (1.5f + _sequence % 4 * 0.5f));
            }
            _level = Mathf.MoveTowards(_level, _goal, _darkSpeed * Time.deltaTime);
            Paint();
            if (_closing && _level <= 0f)
            {
                GetComponentsInChildren(false, _children);
                foreach (var child in _children) child.Recycle();
                _children.Clear();
                Pool.Return(this);
            }
        }

        private void Paint()
        {
            if (_compact || !_dark) return;
            if (_camera != null)
            {
                var at = new Vector3(_camera.position.x, _camera.position.y, 0f);
                _dark.transform.position = at;
            }
            _tint.a = _level * 0.78f;
            _dark.color = _tint;
        }
    }
}
