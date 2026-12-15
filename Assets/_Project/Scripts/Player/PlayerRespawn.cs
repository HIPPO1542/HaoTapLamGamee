using System.Collections;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>
    /// TẠM cho bản chơi thử: gục thì nằm tại chỗ vài giây rồi về điểm xuất phát với HP/KI đầy, không mất gì.
    /// Luật hồi sinh thật chờ Hào chốt.
    /// </summary>
    [RequireComponent(typeof(CharacterStatsComponent), typeof(Rigidbody2D))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float _delay = 3f;
        [SerializeField] private Transform _visual;

        private CharacterStats _stats;
        private Rigidbody2D _body;

        public float Delay => _delay;
        public Vector3 StartPosition { get; private set; }

        /// <summary>Tool Editor gán hình nhân vật.</summary>
        public void Setup(Transform visual) => _visual = visual;

        private void Awake()
        {
            _stats = GetComponent<CharacterStatsComponent>().Stats;
            _body = GetComponent<Rigidbody2D>();
            StartPosition = transform.position;
        }

        private void OnEnable() => _stats.Died += OnDied;
        private void OnDisable() => _stats.Died -= OnDied;

        private void OnDied() => StartCoroutine(Revive());

        private IEnumerator Revive()
        {
            if (_visual != null) _visual.localRotation = Quaternion.Euler(0f, 0f, 90f);
            yield return new WaitForSeconds(_delay);
            if (_visual != null) _visual.localRotation = Quaternion.identity;
            _body.linearVelocity = Vector2.zero;
            _body.position = StartPosition;
            transform.position = StartPosition;
            _stats.RestoreAll();
        }
    }
}
