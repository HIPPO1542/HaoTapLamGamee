using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Elements
{
    /// <summary>
    /// Lựa chọn một trong vài bộ chiêu (Dị Biến, Lĩnh Vực).
    /// Game thật: chọn khi đột phá. Bản thử: một phím đổi lần lượt.
    /// </summary>
    public abstract class SwitchableChoice<T> : MonoBehaviour where T : ScriptableObject
    {
        [SerializeField] private List<T> _choices = new List<T>();
        [Tooltip("Chỉ dùng cho bản thử: phím đổi lần lượt. Để trống = không cho đổi")]
        [SerializeField] private string _switchKey = "";

        private InputAction _switchAction;
        private int _index;

        public T Current => _choices.Count > 0 ? _choices[_index] : null;
        public IReadOnlyList<T> Choices => _choices;

        public event Action Changed;

        /// <summary>Tool Editor gán danh sách và phím đổi.</summary>
        public void Setup(List<T> choices, string switchKey)
        {
            _choices = choices.FindAll(Available);
            _index = 0;
            _switchKey = switchKey;
        }

        protected virtual bool Available(T item) => item != null;

        private void Awake()
        {
            _choices.RemoveAll(item => !Available(item));
#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(_switchKey)) _switchAction = new InputAction("Switch" + typeof(T).Name, InputActionType.Button, _switchKey);
#endif
        }

        private void OnEnable() => _switchAction?.Enable();
        private void OnDisable() => _switchAction?.Disable();
        private void OnDestroy() => _switchAction?.Dispose();

        private void Update()
        {
            if (_switchAction != null && _switchAction.WasPressedThisFrame()) Select(_index + 1);
        }

        /// <summary>Chọn theo số thứ tự, quá cuối thì quay lại đầu.</summary>
        public void Select(int index)
        {
            if (_choices.Count == 0 || index < 0) return;
            _index = index % _choices.Count;
            Changed?.Invoke();
        }
    }
}
