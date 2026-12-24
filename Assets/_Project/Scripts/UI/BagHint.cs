using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    internal sealed class BagHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private RectTransform _tip;
        private Text _text;
        public string Caption { get; set; }
        public void Bind(Transform page)
        {
            _tip = page.Find("BagHint") as RectTransform;
            if (!_tip)
            {
                var box = Box(page,"BagHint",0,0,402,84,Night);
                Placeholder.HudFrames.Paint(box,GameUiTheme.Frame);
                _tip=box.rectTransform;
                Label(_tip,"",0,0,378,72,18,Paper);
                _tip.gameObject.SetActive(false);
            }
            _text = _tip.GetComponentInChildren<Text>(true);
        }
        public void OnPointerEnter(PointerEventData e)
        {
            if (string.IsNullOrEmpty(Caption)) return;
            _text.text=Caption;
            _tip.anchoredPosition=Vector2.up*(_tip.parent.InverseTransformPoint(transform.position).y>0?-170:146);
            _tip.gameObject.SetActive(true);
            _tip.SetAsLastSibling();
        }
        public void OnPointerExit(PointerEventData e) => Hide();
        private void OnDisable() => Hide();
        private void Hide() { if (_tip && _text && _text.text == Caption) _tip.gameObject.SetActive(false); }
    }
}
