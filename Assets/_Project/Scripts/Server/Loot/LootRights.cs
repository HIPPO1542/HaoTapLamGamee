namespace MaPhap.World
{
    /// <summary>
    /// Quyền nhặt đồ quái thường và Tinh Anh: 15 giây đầu chỉ người gây nhiều sát thương nhất nhặt được,
    /// sau đó ai cũng nhặt được trong 45 giây rồi biến mất.
    /// </summary>
    public readonly struct LootRights
    {
        public const float OwnerSeconds = 15f;
        public const float PublicSeconds = 45f;

        private readonly object _owner;
        private readonly float _exclusive;
        private readonly float _droppedAt;

        public LootRights(object owner, float droppedAt, bool boss = false)
        {
            _owner = owner;
            _exclusive = boss ? 30f : OwnerSeconds;
            _droppedAt = droppedAt;
        }

        public bool OwnedBy(object who) => ReferenceEquals(_owner,who);
        public bool Expired(float now) => now >= _droppedAt + OwnerSeconds + PublicSeconds;

        public bool CanPick(object who, float now)
        {
            if (who == null || Expired(now)) return false;
            return _owner == null || ReferenceEquals(_owner, who) || now >= _droppedAt + _exclusive;
        }
    }
}
