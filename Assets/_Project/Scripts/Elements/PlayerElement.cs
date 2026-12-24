using System;
using System.Collections.Generic;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Elements
{
    /// <summary>
    /// Hệ nguyên tố nhân vật đang dùng.
    /// Game thật: chọn 1 hệ khi tạo nhân vật. Bản thử: bật _allowKeySwitch để đổi hệ bằng phím Q.
    /// </summary>
    public class PlayerElement : MonoBehaviour
    {
        [SerializeField] private List<ElementDefinition> _elements = new List<ElementDefinition>();
        [SerializeField] private int _startIndex;
        [Tooltip("Nhận buff chỉ số của hệ")]
        [SerializeField] private CharacterStatsComponent _stats;
        [Tooltip("Chỉ dùng cho bản thử: phím Q đổi lần lượt Kim → Mộc → Thủy → Hỏa → Thổ")]
        [SerializeField] private bool _allowKeySwitch = true;

        private InputAction _switchAction;
        private int _index;

        public ElementDefinition Current => _elements.Count > 0 ? _elements[_index] : null;
        public int Index => _index;
        public IReadOnlyList<ElementDefinition> Elements => _elements;

        public event Action<ElementDefinition> Changed;

        /// <summary>Tool Editor gán danh sách hệ.</summary>
        public void Setup(List<ElementDefinition> elements, int startIndex, CharacterStatsComponent stats)
        {
            _elements = elements;
            _stats = stats;
            _startIndex = startIndex;
            _index = Mathf.Clamp(startIndex, 0, Mathf.Max(0, elements.Count - 1));
        }

        private void Awake()
        {
            _index = Mathf.Clamp(_startIndex, 0, Mathf.Max(0, _elements.Count - 1));
            _switchAction = new InputAction("SwitchElement", InputActionType.Button);
            _switchAction.AddBinding("<Keyboard>/q");
            _switchAction.AddBinding("<Gamepad>/rightShoulder");
        }

        private void Start() => ApplyBonus();

        private void OnEnable() { if (Application.isEditor && _allowKeySwitch) _switchAction.Enable(); }
        private void OnDisable() => _switchAction.Disable();
        private void OnDestroy() => _switchAction.Dispose();

        private void Update()
        {
            if (Application.isEditor && _allowKeySwitch && _switchAction.WasPressedThisFrame()) Next();
        }

        public void Next() => SetIndex(NextIndex(_index, _elements.Count));

        public bool Set(ElementType type)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                if (_elements[i] != null && _elements[i].Type == type)
                {
                    SetIndex(i);
                    return true;
                }
            }
            return false;
        }

        private void SetIndex(int index)
        {
            if (_elements.Count == 0) return;
            _index = index;
            ApplyBonus();
            Changed?.Invoke(Current);
        }

        private void ApplyBonus()
        {
            if (_stats != null && Current != null) _stats.Stats.SetBonus(Current.Bonus);
        }

        public static int NextIndex(int index, int count) => count <= 0 ? 0 : (index + 1) % count;
    }
}
