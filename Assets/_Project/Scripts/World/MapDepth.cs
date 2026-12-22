using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    // Các dải cảnh không có collider. Dịch cả nhóm sau camera, không dịch từng bụi cây.
    [DefaultExecutionOrder(115)]
    [DisallowMultipleComponent]
    public sealed class MapDepth : MonoBehaviour
    {
        private DepthArt _art;
        private Camera _camera;
        private Transform _ridge, _fringe;
        private PlayerMotor2D _player;
        private SpriteRenderer _body, _shadow;
        private float _ridgeHeight, _halfHeight;
        private bool _cave;
        private Vector2 _lastNormal;
        private Vector3 _previous = Vector3.positiveInfinity;

        internal void Build(OriginJourney journey)
        {
            _camera = Camera.main;
            string scene = gameObject.scene.name;
            _cave = scene == "Map_HangSoi";
            bool backdrop = journey && !journey.Station && !_cave;
            ElementType region = !journey ? ElementType.Moc : journey.Home ? journey.Profile.Element : journey.Profile.Local;
            _art = new DepthArt(region, scene, backdrop);
            _ridgeHeight = scene switch
            {
                "Map_BiaRung" => 9.8f, "Map_DuongMon" => 9f, "Map_CanhDong" => 7.6f,
                "Map_TanTich" => 9.4f, _ => 7.9f
            };
            if (backdrop) _ridge = Strip("Sườn xa", _art.Horizon, -74, 1.55f, _ridgeHeight);
            _fringe = Strip("Tiền cảnh", _art.Foreground, 22, 1, _cave ? -1.8f : 1.5f);

            foreach (var npc in GetComponentsInChildren<NpcIdle>())
            {
                var b = npc.GetComponent<SpriteRenderer>().bounds;
                var shade = Image("Bóng NPC", _art.Shadow, transform, 3);
                shade.transform.position = new Vector3(b.center.x, b.min.y + .04f);
            }
            _player = journey ? journey.GetComponent<PlayerMotor2D>() : FindAnyObjectByType<PlayerMotor2D>();
            if (_player && _player.TryGetComponent<Damageable>(out var damageable))
            {
                _body = damageable.Visual;
                _shadow = Image("Bóng chân", _art.Shadow, transform, 4);
                _shadow.enabled = false;
            }
        }

        private static SpriteRenderer Image(string label, Sprite sprite, Transform parent, int order)
        {
            var image = new GameObject(label).AddComponent<SpriteRenderer>();
            image.transform.SetParent(parent, false);
            image.sprite = sprite;
            image.sortingOrder = order;
            return image;
        }

        private Transform Strip(string label, Sprite sprite, int order, float stretch, float height)
        {
            var group = new GameObject(label).transform;
            group.SetParent(transform, false);
            float width = sprite.bounds.size.x;
            // Các bản sao nằm ngoài khung nhìn được Unity tự loại. Đủ cả màn siêu rộng.
            for (int i = -1; i <= 1; i++)
                Image(label, sprite, group, order).transform.localPosition = Vector3.right * (i * width);
            group.localScale = new Vector3(stretch, height / sprite.bounds.size.y, 1);
            return group;
        }

        private static float Wrap(float eye, float rate, float width) =>
            eye + width * .5f - Mathf.Repeat(eye * rate + width * .5f, width);

        private void LateUpdate()
        {
            if (!_camera) return;
            Vector3 eye = _camera.transform.position;
            float half = _camera.orthographicSize;
            if (eye != _previous || _halfHeight != half)
            {
                _previous = eye;
                _halfHeight = half;
                if (_ridge)
                {
                    float tile = _art.Horizon.bounds.size.x * _ridge.localScale.x;
                    _ridge.position = new Vector3(Wrap(eye.x, .43f, tile), _ridgeHeight * .5f - 2.2f + (eye.y - 4) * .29f);
                }
                // Tiền cảnh rời màn hình khi bay lên. Luôn chừa chỗ cho chân và thanh chiêu.
                float rise = Mathf.Max(0, eye.y - 4f);
                float y = _cave ? eye.y + half - .31f + rise * .07f : eye.y - half - rise * .30f + .41f;
                float span = _art.Foreground.bounds.size.x;
                _fringe.position = new Vector3(Wrap(eye.x, 1.16f, span), y);
            }
            if (!_shadow || !_player) return;
            bool onGround = _player.IsGrounded && !_player.IsFlying && _body && _body.enabled;
            if (_shadow.enabled != onGround) _shadow.enabled = onGround;
            if (!onGround) return;
            var normal = _player.GroundNormal;
            var at = _player.transform.position;
            at.y -= .73f + _player.GroundGap;
            _shadow.transform.position = at;
            if (_lastNormal != normal)
            {
                _lastNormal = normal;
                _shadow.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(-normal.x, normal.y) * Mathf.Rad2Deg);
            }
        }

        private void OnDestroy() => _art?.Dispose();
    }
}
