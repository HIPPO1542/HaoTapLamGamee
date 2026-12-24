using System;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Các ô kỹ năng đã mở. Ô 1 có từ đầu; ô 2–5 sau này do NPC Đạo Sư mở lần lượt,
    /// ô 6–7 mở ở Đột phá lần 1, ô 8 mở ở Đột phá lần 2.
    /// </summary>
    public class SkillUnlocks : MonoBehaviour
    {
        public const int SlotCount = 8;

        [Tooltip("Mở sẵn từ ô 1 đến ô này")]
        [SerializeField, Range(1, SlotCount)] private int _openFromStart = 1;

        private bool[] _open;

        public event Action Changed;

#if UNITY_EDITOR
        public bool PreviewAll { get; private set; }
        public bool FreePreviewKi { get; private set; }

        // Overlay the campaign locks. A quest may still update _open while previewing.
        public void PreviewSkills(bool enabled, bool freeKi)
        {
            FreePreviewKi = enabled && freeKi;
            if (PreviewAll == enabled) return;
            PreviewAll = enabled;
            var element = GetComponent<Elements.PlayerElement>();
            element.enabled = enabled;
            GetComponent<Elements.PlayerVariant>().enabled = enabled;
            GetComponent<Elements.PlayerDomain>().enabled = enabled;
            if (!enabled) element.Set(GetComponent<World.OriginJourney>().Profile.Element);
            Changed?.Invoke();
        }
#endif

        /// <summary>Tool Editor đặt số ô mở sẵn.</summary>
        public void Setup(int openFromStart) => _openFromStart = openFromStart;

        public bool IsUnlocked(int slot)
        {
            Ensure();
            if (slot < 1 || slot > SlotCount) return false;
#if UNITY_EDITOR
            if (PreviewAll) return true;
#endif
            return _open[slot - 1];
        }

        /// <summary>Mở hoặc khóa một ô.</summary>
        public void Set(int slot, bool open)
        {
            Ensure();
            if (slot < 1 || slot > SlotCount || _open[slot - 1] == open) return;
            _open[slot - 1] = open;
            Changed?.Invoke();
        }

        private void Ensure()
        {
            if (_open != null) return;
            _open = new bool[SlotCount];
            for (int i = 0; i < SlotCount; i++) _open[i] = i < _openFromStart;
        }
    }
}
