using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Input
{
    /// <summary>
    /// Đọc bàn phím/tay cầm bằng Input System.
    /// Phím tạm thời: A/D hoặc ←/→ đi; Space nhảy; F bật/tắt bay; khi bay W/S hoặc ↑/↓ lên xuống.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerInput
    {
        private InputAction _move;
        private InputAction _jump;
        private InputAction _fly;
        private bool _jumpQueued;
        private bool _flyQueued;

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

            _fly = new InputAction("FlyToggle", InputActionType.Button);
            _fly.AddBinding("<Keyboard>/f");
            _fly.AddBinding("<Gamepad>/buttonNorth");
        }

        private void OnEnable()
        {
            _move.Enable();
            _jump.Enable();
            _fly.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _jump.Disable();
            _fly.Disable();
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _jump.Dispose();
            _fly.Dispose();
        }

        private void Update()
        {
            if (_jump.WasPressedThisFrame()) _jumpQueued = true;
            if (_fly.WasPressedThisFrame()) _flyQueued = true;
        }

        public bool ConsumeJump()
        {
            bool value = _jumpQueued;
            _jumpQueued = false;
            return value;
        }

        public bool ConsumeFlyToggle()
        {
            bool value = _flyQueued;
            _flyQueued = false;
            return value;
        }
    }
}
