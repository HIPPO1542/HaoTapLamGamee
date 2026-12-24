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

        private Text _seconds;
        private int _shown;

        public Sprite IconSprite => _icon != null ? _icon.sprite : null;

        // Giữ hình nguồn theo kỹ năng. Thanh chiêu và sách cùng dùng bản pixel khi có.
        public Sprite DisplayIcon => _icon != null ? _icon.overrideSprite : null;

        public void SetIcon(Sprite sprite, Sprite stamp=null)
        {
            if (_icon == null) return;
            _icon.sprite = sprite;
            _icon.overrideSprite = stamp;
            _icon.enabled = !Locked && DisplayIcon != null;
        }

        public bool Locked => _lock != null && _lock.activeSelf;

        public void SetLocked(bool locked)
        {
            if (_lock != null) _lock.SetActive(locked);
            if (_icon != null) _icon.enabled = !locked && DisplayIcon != null;
        }

        /// <summary>0 = sẵn sàng, 1 = vừa dùng.</summary>
        public void SetCooldown(float fraction, float remaining = 0f)
        {
            if (_cooldown == null) return;
            // Giới hạn việc dựng lại mesh của thanh hồi, vẫn báo sẵn sàng ngay khi hết giờ.
            float fill = Mathf.Ceil(Mathf.Clamp01(fraction) * 60f) / 60f;
            if (_cooldown.fillAmount != fill) _cooldown.fillAmount = fill;
            bool active = fraction > 0f;
            if (_cooldown.enabled != active) _cooldown.enabled = active;
            int seconds = !Locked && remaining >= 1f ? Mathf.CeilToInt(remaining) : 0;
            if (seconds == _shown) return;
            if (!_seconds)
            {
                var label = _cooldown.transform.parent.Find("Seconds");
                if (!label) return;
                _seconds = label.GetComponent<Text>();
            }
            _shown = seconds;
            _seconds.enabled = seconds > 0;
            if (seconds > 0) _seconds.text = seconds.ToString();
        }
    }
}
