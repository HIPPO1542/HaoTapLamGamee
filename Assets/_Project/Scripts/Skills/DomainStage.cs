using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Phần nhìn của Lĩnh Vực: trời sập tối khi vận, lóe một nhịp khi mở, vật chủ khổng lồ giáng xuống sau lưng,
    /// năng lượng trồi dọc mặt đất báo đúng phạm vi. Chỉ là hình.
    /// </summary>
    public class DomainStage : MonoBehaviour
    {
        // Nền trời, núi, đồi nằm dưới -80; đất ở 0; người và quái từ 5 trở lên.
        private const int DarkOrder = -10, CoreOrder = -5, EdgeBack = 4, EdgeFront = 13, FlashOrder = 40;
        private const float FlashTime = 0.14f, FadeTime = 0.25f;

        private Transform _camera;
        private SpriteRenderer _dark, _flash;
        private StagedFx _core;
        private Color _tint;
        private float _level, _goal, _darkSpeed, _flashLeft, _until = float.MaxValue;
        private bool _closing;

        /// <summary>Bắt đầu vận: trời tối dần trong <paramref name="castTime"/> giây.</summary>
        public static DomainStage Begin(Sprite white, Color color, float castTime)
        {
            var stage = new GameObject("Skill8_Stage").AddComponent<DomainStage>();
            stage._camera = Camera.main != null ? Camera.main.transform : null;
            stage._tint = Color.Lerp(new Color(0.02f, 0.01f, 0.06f), color, 0.14f);
            stage._dark = stage.Sheet("Dark", white, DarkOrder);
            stage._flash = stage.Sheet("Flash", white, FlashOrder);
            stage._goal = 0.9f;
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

        /// <summary>Mở Lĩnh Vực: lóe sáng, vật chủ giáng xuống, năng lượng lan từ giữa ra hai mép phạm vi.</summary>
        public void Open(Vector2 center, float radius, float duration, Sprite[] core, Sprite[] edge, bool coreOnGround)
        {
            _level = _goal;
            _flashLeft = FlashTime;
            _until = Time.time + duration;
            Vector2 ground = SkillGround.Below(center);
            if (core != null && core.Length > 0)
            {
                float lift = coreOnGround ? 0f : 1.1f; // hình neo ở đáy
                _core = StagedFx.Spawn("Skill8_Core", core, ground + new Vector2(0f, lift), 1f, CoreOrder, 12f,
                    Mathf.Max(0, core.Length - 2), core.Length - 1, duration);
                if (_core != null) _core.transform.SetParent(transform, true);
            }
            if (edge == null || edge.Length == 0 || edge[0] == null) return;
            float step = edge[0].bounds.size.x * 0.85f;
            int half = Mathf.Max(1, Mathf.FloorToInt((radius - step * 0.5f) / step));
            for (int i = -half; i <= half; i++)
            {
                Vector2 at = SkillGround.Below(new Vector2(center.x + i * step, center.y));
                StagedFx e = StagedFx.Spawn("Skill8_Edge", edge, at, Mathf.Abs(i) == half ? 1.35f : 0.8f, Mathf.Abs(i) == half ? EdgeFront : EdgeBack,
                    9f, 0, edge.Length - 1, duration - Mathf.Abs(i) * 0.035f, Mathf.Abs(i) * 0.035f, i < 0);
                if (e != null) e.transform.SetParent(transform, true);
            }
        }

        /// <summary>Đóng sớm (bị ngắt, hết giờ).</summary>
        public void Close()
        {
            if (_closing) return;
            _closing = true;
            _goal = 0f;
            _darkSpeed = 0.9f / FadeTime;
            foreach (StagedFx fx in GetComponentsInChildren<StagedFx>()) fx.End();
        }

        private void LateUpdate()
        {
            if (Time.time >= _until) Close();
            _level = Mathf.MoveTowards(_level, _goal, _darkSpeed * Time.deltaTime);
            _flashLeft -= Time.deltaTime;
            Paint();
            if (_closing && _level <= 0f) Destroy(gameObject);
        }

        private void Paint()
        {
            if (_camera != null)
            {
                var at = new Vector3(_camera.position.x, _camera.position.y, 0f);
                _dark.transform.position = at;
                _flash.transform.position = at;
            }
            _tint.a = _level;
            _dark.color = _tint;
            _flash.enabled = _flashLeft > 0f;
            _flash.color = new Color(1f, 1f, 1f, 0.75f * Mathf.Clamp01(_flashLeft / FlashTime));
        }
    }
}
