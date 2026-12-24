using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>Khung thông tin quái đang được chọn (trên phải, dưới tên map): chân dung, tên, máu, chỉ số, trạng thái.</summary>
    [DefaultExecutionOrder(120)]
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

        private FocusTarget _shown;
        private BossBar _boss;
        private TargetReticle _reticle;
        private HudController _hud;
        private void Start()
        {
            _hud=GetComponent<HudController>();
            if (_hud) _reticle=new TargetReticle(_hud.GetComponent<Canvas>());
        }
        private CombatStrip _strip;
        private int _mask;
        private StatusEffects _effects;
        private long _hp, _maxHp, _attack, _armor;
        private float _nextStatus;
        private ElementType? _affinity;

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
            _reticle?.Tick(target,visible && !_hud.MenuOpen);
            if (_panel.activeSelf != visible) _panel.SetActive(visible);
            if (!visible) { _shown = null; return; }

            bool changed = target != _shown;
            if (changed)
            {
                _shown = target;
                _effects = target.GetComponent<StatusEffects>();
                var boss = _effects && _effects.IsBoss ? target.GetComponent<Enemies.EnemyController>() : null;
                if (boss && _boss==null) _boss=new BossBar(_panel.transform);
                _boss?.Bind(boss);
                if (_strip==null && TryGetComponent<HudController>(out var hud))
                {
                    var strip=OriginUi.Box(_panel.transform,"Effects",0,-70,336,35,Color.clear);
                    _strip=new CombatStrip(strip.transform,hud.Frames);
                }
            }
            var portrait = target.Portrait;
            if (changed || _portrait.sprite != portrait)
            {
                _portrait.sprite = portrait;
                _portrait.enabled = portrait != null;
            }
            if (_name.text != target.DisplayName) _name.text = target.DisplayName;

            // Không tạo lại chuỗi số và yêu cầu vẽ chữ khi quái chỉ di chuyển.
            CharacterStats s = target.Damageable.Stats;
            long hp = s.Hp, maxHp = s.MaxHp, attack = s.CongLuc, armor = s.Giap;
            if (changed || hp != _hp || maxHp != _maxHp)
            {
                _hp = hp;
                _maxHp = maxHp;
                _hpFill.fillAmount = maxHp > 0 ? (float)hp / maxHp : 0f;
                _hpText.text = $"{NumberFormat.Full(hp)}/{NumberFormat.Full(maxHp)}";
            }
            ElementType? affinity = ElementAffinity.TryGet(target, out var type) ? type : null;
            if (changed || _attack != attack || _armor != armor || _affinity != affinity)
            {
                _attack = attack;
                _armor = armor;
                _affinity = affinity;
                string info = $"Công Lực {NumberFormat.Full(attack)}   Giáp {NumberFormat.Full(armor)}";
                _info.text = affinity.HasValue ? info + $"   Hệ {ElementName(type)}" : info;
            }
            _boss?.Tick(target.DisplayName,_status.text);
            int mask=0;
            if (_effects)
                for(int i=0;i<14;i++) if (_effects.State.Remaining(i,Time.time)>0) mask|=1<<i;
            if (!changed && mask==_mask && (mask==0 || Time.time < _nextStatus)) return;
            _strip?.Refresh(null,_effects?_effects.State:null,Time.time);
            _nextStatus=Time.time+.1f;
            if (!changed && mask==_mask) return;
            _mask=mask;
            string effects = _effects ? _effects.State.Describe(Time.time) : "";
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
