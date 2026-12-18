using System;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Vàng của nhân vật (không chiếm ô túi). Chưa lưu game.</summary>
    public class PlayerWallet : MonoBehaviour
    {
        public long Gold { get; private set; }
        public event Action<long> Changed;

        public bool Spend(long amount)
        {
            if (amount <= 0 || Gold < amount) return false;
            Gold -= amount;
            Changed?.Invoke(Gold);
            return true;
        }

        public void Add(long amount)
        {
            if (amount <= 0) return;
            Gold = Gold > long.MaxValue - amount ? long.MaxValue : Gold + amount;
            Changed?.Invoke(Gold);
        }
    }
}
