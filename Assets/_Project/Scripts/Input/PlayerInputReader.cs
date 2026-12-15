using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Input
{
    /// <summary>
    /// Đọc bàn phím/tay cầm bằng Input System.
    /// Phím: A/D hoặc ←/→ đi; Space nhảy; W/↑ bật bay và bay lên; khi bay S/↓ hạ xuống, chạm đất thì đáp; J (hoặc phím 1) Chiêu 1 đấm/đá; phím 2 ô kỹ năng 2.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerInput
    {
        private InputAction _move;
        private InputAction _jump;
        private InputAction _attack;
        private bool _jumpQueued;
        private bool _attackQueued;
        // Ô 2 trở đi: phím số cùng tên. Thêm ô mới = tăng LastSkillSlot.
        private const int FirstSkillSlot = 2, LastSkillSlot = 2;
        private readonly InputAction[] _skills = new InputAction[LastSkillSlot - FirstSkillSlot + 1];
        private readonly bool[] _skillQueued = new bool[LastSkillSlot - FirstSkillSlot + 1];

        public Vector2 Move => _move != null ? Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f) : Vector2.zero;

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
            _attack.Enable();
            foreach (InputAction a in _skills) a.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _jump.Disable();
            _attack.Disable();
            foreach (InputAction a in _skills) a.Disable();
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _jump.Dispose();
            _attack.Dispose();
            foreach (InputAction a in _skills) a.Dispose();
        }

        private void Update()
        {
            if (_jump.WasPressedThisFrame()) _jumpQueued = true;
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
