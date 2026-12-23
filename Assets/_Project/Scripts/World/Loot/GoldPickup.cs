using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.World
{
    /// <summary>Một đống Vàng trên đất. Tự biến mất khi hết hạn.</summary>
    [NoAutoStaticsCleanup]
    public class GoldPickup : MonoBehaviour
    {
        private static readonly List<GoldPickup> ActiveList = new List<GoldPickup>();

        public static IReadOnlyList<GoldPickup> Active => ActiveList;
        public long Amount { get; private set; }
        public LootRights Rights { get; private set; }

        public static GoldPickup Spawn(Vector3 position, long amount, object owner, Sprite sprite, bool boss = false)
        {
            var go = new GameObject("Vang");
            go.transform.position = position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 8;
            WorldLabel.Create(go.transform, $"{amount} Vàng [E]", new Vector3(0f, 0.42f, 0f), new Color(1f, 0.88f, 0.42f), 21);
            var pickup = go.AddComponent<GoldPickup>();
            pickup.Amount = amount;
            pickup.Rights = new LootRights(owner, Time.time, boss);
            return pickup;
        }

        private void OnEnable() => ActiveList.Add(this);
        private void OnDisable() => ActiveList.Remove(this);

        private void Update()
        {
            if (Rights.Expired(Time.time)) Destroy(gameObject);
        }

        /// <summary>Nhặt. Trả về số Vàng, 0 nếu chưa có quyền hoặc đã bị nhặt.</summary>
        public long TryPick(object who)
        {
            if (Amount <= 0 || !Rights.CanPick(who, Time.time)) return 0;
            long amount = Amount;
            Amount = 0;
            gameObject.SetActive(false);
            Destroy(gameObject);
            return amount;
        }
    }
}
