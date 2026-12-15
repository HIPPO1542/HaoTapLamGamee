using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>Khung thông tin quái đang được chọn (trên phải, dưới tên map): chân dung, tên, máu, chỉ số, trạng thái.</summary>
    public class TargetFrameView : MonoBehaviour
    {
        [SerializeField] private PlayerFocus _focus;
        [SerializeField] private PlayerElement _element;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Image _portrait;
        [SerializeField] private Text _name;
        [SerializeField] private Image _hpFill;
        [SerializeField] private Text _hpText;
        [SerializeField] private Text _info;
        [SerializeField] private Text _status;

        public bool Visible => _panel != null && _panel.activeSelf;
        public string NameText => _name.text;
        public string HpText => _hpText.text;
        public float HpFill => _hpFill.fillAmount;
        public string InfoText => _info.text;
        public string StatusText => _status.text;

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Bind(PlayerFocus focus, PlayerElement element, GameObject panel, Image portrait, Text name,
            Image hpFill, Text hpText, Text info, Text status)
        {
            _focus = focus; _element = element; _panel = panel; _portrait = portrait; _name = name;
            _hpFill = hpFill; _hpText = hpText; _info = info; _status = status;
        }

        private void LateUpdate() => Show(_focus != null ? _focus.Current : null);

        public void Show(FocusTarget target)
        {
            bool visible = target != null;
            if (_panel.activeSelf != visible) _panel.SetActive(visible);
            if (!visible) return;

            CharacterStats s = target.Damageable.Stats;
            _portrait.sprite = target.Portrait;
            _portrait.enabled = target.Portrait != null;
            _name.text = target.DisplayName;
            _hpFill.fillAmount = s.MaxHp > 0 ? (float)s.Hp / s.MaxHp : 0f;
            _hpText.text = $"{NumberFormat.Full(s.Hp)}/{NumberFormat.Full(s.MaxHp)}";
            string info = $"Công Lực {NumberFormat.Full(s.CongLuc)}   Giáp {NumberFormat.Full(s.Giap)}";
            if (ElementAffinity.TryGet(target, out ElementType type)) info += $"   Hệ {ElementName(type)}";
            _info.text = info;
            var status = target.GetComponent<StatusEffects>();
            string effects = status != null ? status.State.Describe(Time.time) : "";
            _status.text = effects.Length > 0 ? effects : "Bình thường";
        }

        private string ElementName(ElementType type)
        {
            if (_element != null)
                foreach (ElementDefinition e in _element.Elements)
                    if (e != null && e.Type == type) return e.DisplayName;
            return type.ToString();
        }
    }
}
