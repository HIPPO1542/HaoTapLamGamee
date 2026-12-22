using MaPhap.Combat;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    // Bóng chân dùng lại tiếp xúc từ PlayerMotor2D, không dò đất thêm.
    [DefaultExecutionOrder(115)]
    [DisallowMultipleComponent]
    public sealed class MapDepth : MonoBehaviour
    {
        private DepthArt _art;
        private PlayerMotor2D _player;
        private SpriteRenderer _body, _shadow;
        private Vector2 _lastNormal;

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
