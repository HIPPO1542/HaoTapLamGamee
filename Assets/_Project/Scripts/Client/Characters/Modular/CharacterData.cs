using System;

namespace MaPhap.Player
{
    public enum PartSlot { head, body, leg, hair, weapon }
    public enum CharPose { IDLE, WALK, JUMP, FALL, FLY, ATTACK, CAST, LAND, HOVER, RISE, KICK, FINISHER, HURT }

    [Serializable]
    public class PartIndices
    {
        public int head, body, leg, hair, weapon;

        public int this[PartSlot slot] => slot switch
        {
            PartSlot.head => head, PartSlot.body => body, PartSlot.leg => leg,
            PartSlot.hair => hair, PartSlot.weapon => weapon,
            _ => throw new ArgumentOutOfRangeException(nameof(slot))
        };
    }

    [Serializable]
    public sealed class PoseFrame
    {
        public int headIdx, bodyIdx, legIdx, hairIdx, weaponIdx;
        public float offsetX, offsetY;

        public int this[PartSlot slot] => slot switch
        {
            PartSlot.head => headIdx, PartSlot.body => bodyIdx, PartSlot.leg => legIdx,
            PartSlot.hair => hairIdx, PartSlot.weapon => weaponIdx,
            _ => throw new ArgumentOutOfRangeException(nameof(slot))
        };
    }

    [Serializable]
    public sealed class PoseClip
    {
        public string state;
        public float fps;
        public PoseFrame[] frames;
    }

    [Serializable]
    public sealed class CharPoseTable { public PoseClip[] poses; }

    [Serializable]
    public struct PartFrame
    {
        public int id;
        public int dx, dy;
    }

    [Serializable]
    public sealed class CharacterPart
    {
        public int partId;
        public string type;
        public PartFrame[] pi;
    }

    [Serializable]
    public sealed class Costume
    {
        public int partId;
        public int[] parts;
    }

    [Serializable]
    public sealed class PartList
    {
        public PartIndices defaults;
        public CharacterPart[] parts;
        public Costume[] costumes;
    }

    [Serializable]
    public struct ItemStats { public int hp, ki, attack, armor; }

    [Serializable]
    public sealed class CharacterItem
    {
        public int id, partId;
        public string code, name, slot, element, rarity, iconPath, description;
        public ItemStats stats;
        public string equipSlot;
        public int tier, critPercent;
        public Recovery regen;
        [Serializable] public sealed class Recovery { public int per10s; }

        public int GearSlot => equipSlot switch
        {
            "ao" => 0, "quan" => 1, "gang" => 2, "giay" => 3, "orb" => 4,
            _ => slot == "costume" ? 5 : -1
        };

        public string GearDetail => GearSlot switch
        {
            0 => $"+{stats.armor:N0} Giáp",
            1 => $"+{stats.hp:N0} HP • hồi {regen?.per10s:N0} HP/10s",
            2 => $"+{stats.attack:N0} Công Lực",
            3 => $"+{stats.ki:N0} KI • hồi {regen?.per10s:N0} KI/10s",
            4 => $"+{critPercent}% Chí mạng",
            5 => "Ngoại hình • không cộng chỉ số",
            _ => description
        };
    }

    [Serializable]
    public sealed class ItemList { public CharacterItem[] items; }
}
