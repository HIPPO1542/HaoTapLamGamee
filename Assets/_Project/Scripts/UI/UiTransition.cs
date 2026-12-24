using UnityEngine;

namespace MaPhap.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    internal sealed class UiTransition : MonoBehaviour
    {
        private CanvasGroup _group;
        private float _progress;
        private bool _opening;
        private Vector3 _scale;
        public static void Show(Transform panel, bool open = true)
        {
            if (!panel.TryGetComponent<UiTransition>(out var fx)) fx=panel.gameObject.AddComponent<UiTransition>();
            fx._group = panel.GetComponent<CanvasGroup>();
            if (!fx.enabled || fx._scale == Vector3.zero) fx._scale = panel.localScale;
            fx._opening = open;
            fx._group.blocksRaycasts = fx._group.interactable = open;
            if (!panel.gameObject.activeSelf) fx._progress = 0;
            if (!open && fx._progress<=0) { panel.gameObject.SetActive(false); return; }
            panel.gameObject.SetActive(true);
            fx.enabled = true;
            fx.Apply();
        }
        private void Apply()
        {
            float t = 1 - Mathf.Pow(1-_progress,3);
            _group.alpha = t;
            transform.localScale = _scale * (.965f + .035f*t);
        }
        private void Update()
        {
            _progress = Mathf.MoveTowards(_progress,_opening?1:0,Time.unscaledDeltaTime/GameUiTheme.Motion);
            Apply();
            if (_progress != (_opening?1:0)) return;
            transform.localScale = _scale;
            enabled = false;
            if (!_opening) gameObject.SetActive(false);
        }
    }
}
