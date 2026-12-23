using MaPhap.Combat;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    // Chiếu bóng từ vị trí đã nội suy để bám đúng chân giữa hai bước vật lý.
    [DefaultExecutionOrder(115)]
    [DisallowMultipleComponent]
    public sealed class MapDepth : MonoBehaviour
    {
        private DepthArt _art;
        private PlayerMotor2D _player;
        private SpriteRenderer _body, _shadow;
        private Vector2 _lastNormal;
        private Collider2D _feet;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[16];
        private ContactFilter2D _ground;

        internal void Build(OriginJourney journey)
        {
            _art = new DepthArt();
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
                _feet = _player.GetComponent<Collider2D>();
                _ground = new ContactFilter2D { useTriggers = false };
                _ground.SetNormalAngle(45f, 135f);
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

        private void LateUpdate()
        {
            if (!_shadow) return;
            if (!_player || !_feet || !_body || !_body.enabled || !_body.gameObject.activeInHierarchy || !Project(out var hit, out float height))
            {
                _shadow.enabled = false;
                return;
            }
            _shadow.enabled = true;
            var normal = hit.normal;
            _shadow.transform.position = hit.point + Vector2.up * .025f;
            float scale = Mathf.Lerp(1f, .68f, height / 8f);
            _shadow.transform.localScale = new Vector3(scale, scale, 1f);
            if (_lastNormal != normal)
            {
                _lastNormal = normal;
                _shadow.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(-normal.x, normal.y) * Mathf.Rad2Deg);
            }
        }

        private bool Project(out RaycastHit2D hit, out float height)
        {
            Vector2 foot = _player.transform.position;
            foot.y -= _feet.bounds.extents.y - _feet.offset.y;
            // Các bề mặt có thể đứng gồm nền tĩnh, dốc và bục một chiều.
            int count = Physics2D.Raycast(foot + Vector2.up * .1f, Vector2.down, _ground, _hits);
            for (int i = 0; i < count; i++)
            {
                hit = _hits[i];
                if (hit.distance <= 0f || hit.collider == _feet ||
                    (hit.rigidbody && hit.rigidbody.bodyType == RigidbodyType2D.Dynamic) ||
                    hit.collider.GetComponentInParent<Damageable>()) continue;
                height = Mathf.Max(0f, foot.y - hit.point.y);
                return true;
            }
            hit = default;
            height = 0f;
            return false;
        }

        private void OnDestroy() => _art?.Dispose();
    }
}
