using System.Collections;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Combat
{
    /// <summary>Cọc tập (vật thử tạm thời): hết HP thì hồi đầy sau một lúc. Không cho Tinh Lực/Tinh Năng.</summary>
    [RequireComponent(typeof(Damageable))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private float _reviveDelay = 1f;

        private Damageable _damageable;

        private void Awake()
        {
            _damageable = GetComponent<Damageable>();
        }

        private void OnEnable()
        {
            _damageable.Stats.Died += OnDied;
        }

        private void OnDisable()
        {
            _damageable.Stats.Died -= OnDied;
        }

        private void OnDied() => StartCoroutine(Revive());

        private IEnumerator Revive()
        {
            yield return new WaitForSeconds(_reviveDelay);
            _damageable.Stats.RestoreAll();
        }
    }
}
