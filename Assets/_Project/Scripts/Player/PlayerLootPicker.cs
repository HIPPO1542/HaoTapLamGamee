using MaPhap.Stats;
using MaPhap.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Player
{
    /// <summary>Phím E nhặt đống Vàng gần nhất. Tự nhặt là Bùa trong Shop (file kinh tế) nên mặc định phải bấm.</summary>
    [RequireComponent(typeof(PlayerWallet), typeof(CharacterStatsComponent))]
    public class PlayerLootPicker : MonoBehaviour
    {
        [SerializeField] private float _range = 1.5f;

        private InputAction _pick;
        private PlayerWallet _wallet;
        private CharacterStatsComponent _stats;

        private void Awake()
        {
            _wallet = GetComponent<PlayerWallet>();
            _stats = GetComponent<CharacterStatsComponent>();
            _pick = new InputAction("PickLoot", InputActionType.Button);
            _pick.AddBinding("<Keyboard>/e");
        }

        private void OnEnable() => _pick.Enable();
        private void OnDisable() => _pick.Disable();
        private void OnDestroy() => _pick.Dispose();

        private void Update()
        {
            if (_pick.WasPressedThisFrame()) TryPickNearest();
        }

        /// <summary>Nhặt đống gần nhất mà mình có quyền. Trả về số Vàng nhận được.</summary>
        public long TryPickNearest()
        {
            if (_stats.Stats.IsDead) return 0;
            GoldPickup best = null;
            float bestDistance = _range;
            foreach (GoldPickup p in GoldPickup.Active)
            {
                float d = Vector2.Distance(p.transform.position, transform.position);
                if (d > bestDistance || !p.Rights.CanPick(_stats.Stats, Time.time)) continue;
                best = p;
                bestDistance = d;
            }
            long amount = best != null ? best.TryPick(_stats.Stats) : TreasureChest.OpenNear(transform.position);
            _wallet.Add(amount);
            return amount;
        }
    }
}
