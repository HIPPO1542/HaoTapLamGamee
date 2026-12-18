using UnityEngine;

namespace MaPhap.UI
{
    public enum HudIcon { Quest, Bag, Fist, Guild, Options, Coat, Trousers, Gloves, Boots, Orb, Mask, Potion, Gold, Gem, Fruit, Flag, Rest, Gate, Chest, Lens, Map, Book, Hammer, Mail, Members }

    public sealed class HudIcons : ScriptableObject
    {
        [SerializeField] private Sprite[] _images;
        public Sprite this[HudIcon icon] => _images[(int)icon];
    }
}
