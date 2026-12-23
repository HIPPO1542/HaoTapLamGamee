using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Input
{
    /// <summary>
    /// Đọc bàn phím/tay cầm bằng Input System.
    /// Phím: A/D hoặc ←/→ đi; W/↑ hoặc Space nhảy, bấm lần nữa khi đang trên không thì bay; khi bay W/S lên xuống, chạm đất thì đáp; J (hoặc phím 1) Chiêu 1 đấm/đá; phím 2–8 ô kỹ năng 2–8.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerInput
    {
        private InputAction _move;
        private InputAction _jump;
        // Tách khỏi Space để đang giữ W mà bấm Space vẫn tính là một lần bấm mới.
        private InputAction _jumpUp;
        private InputAction _attack;
        private bool _jumpQueued;
        private bool _attackQueued;
        // Ô 2–8: phím số cùng tên.
        private const int FirstSkillSlot = 2, LastSkillSlot = 8;
        private readonly InputAction[] _skills = new InputAction[LastSkillSlot - FirstSkillSlot + 1];
        private readonly bool[] _skillQueued = new bool[LastSkillSlot - FirstSkillSlot + 1];

        public Vector2 Move => _move != null ? Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f) : Vector2.zero;

        public bool HoldAltitude => _jump != null && _jump.IsPressed();

        internal bool KeyboardMove => _move?.activeControl?.device is Keyboard;

        private void Awake()
        {
            _move = new InputAction("Move", InputActionType.Value);
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            _move.AddBinding("<Gamepad>/leftStick");

            _jump = new InputAction("Jump", InputActionType.Button);
            _jump.AddBinding("<Keyboard>/space");
            _jump.AddBinding("<Gamepad>/buttonSouth");

            _jumpUp = new InputAction("JumpUp", InputActionType.Button);
            _jumpUp.AddBinding("<Keyboard>/w");
            _jumpUp.AddBinding("<Keyboard>/upArrow");

            _attack = new InputAction("Skill1", InputActionType.Button);
            _attack.AddBinding("<Keyboard>/j");
            _attack.AddBinding("<Keyboard>/1");
            _attack.AddBinding("<Gamepad>/buttonWest");

            for (int i = 0; i < _skills.Length; i++)
            {
                int slot = FirstSkillSlot + i;
                _skills[i] = new InputAction($"Skill{slot}", InputActionType.Button);
                _skills[i].AddBinding($"<Keyboard>/{slot}");
            }
        }

        private void OnEnable()
        {
            _move.Enable();
            _jump.Enable();
            _jumpUp.Enable();
            _attack.Enable();
            foreach (InputAction a in _skills) a.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _jump.Disable();
            _jumpUp.Disable();
            _attack.Disable();
            foreach (InputAction a in _skills) a.Disable();
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _jump.Dispose();
            _jumpUp.Dispose();
            _attack.Dispose();
            foreach (InputAction a in _skills) a.Dispose();
        }

        private void Update()
        {
            if (_jump.WasPressedThisFrame() || _jumpUp.WasPressedThisFrame()) _jumpQueued = true;
            if (_attack.WasPressedThisFrame()) _attackQueued = true;
            for (int i = 0; i < _skills.Length; i++)
                if (_skills[i].WasPressedThisFrame()) _skillQueued[i] = true;
        }

        public bool ConsumeJump()
        {
            bool value = _jumpQueued;
            _jumpQueued = false;
            return value;
        }

        public bool ConsumeSkill(int slot)
        {
            int i = slot - FirstSkillSlot;
            if (i < 0 || i >= _skillQueued.Length) return false;
            bool value = _skillQueued[i];
            _skillQueued[i] = false;
            return value;
        }

        public bool ConsumeAttack()
        {
            bool value = _attackQueued;
            _attackQueued = false;
            return value;
        }
    }
}
