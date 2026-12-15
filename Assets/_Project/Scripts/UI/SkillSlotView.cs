using System;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>Một ô kỹ năng (phím 1–8) ở thanh kỹ năng.</summary>
    [Serializable]
    public class SkillSlotView
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image _cooldown;
        [SerializeField] private GameObject _lock;

        public SkillSlotView(Image icon, Image cooldown, GameObject lockOverlay)
        {
            _icon = icon;
            _cooldown = cooldown;
            _lock = lockOverlay;
        }

        public Sprite IconSprite => _icon != null ? _icon.sprite : null;

        /// <summary>Đổi icon (ô 2 đổi theo hệ).</summary>
        public void SetIcon(Sprite sprite)
        {
            if (_icon == null) return;
            _icon.sprite = sprite;
            _icon.enabled = !Locked && sprite != null;
        }

        public bool Locked => _lock != null && _lock.activeSelf;

        public void SetLocked(bool locked)
        {
            if (_lock != null) _lock.SetActive(locked);
            if (_icon != null) _icon.enabled = !locked && _icon.sprite != null;
        }

        /// <summary>0 = sẵn sàng, 1 = vừa dùng.</summary>
        public void SetCooldown(float fraction)
        {
            if (_cooldown == null) return;
            _cooldown.fillAmount = Mathf.Clamp01(fraction);
            _cooldown.enabled = fraction > 0f;
        }
    }
}
