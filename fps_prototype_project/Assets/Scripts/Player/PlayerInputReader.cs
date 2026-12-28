using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace FPS
{
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Movement Actions")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _lookAction;
        [SerializeField] private InputActionReference _jumpAction;
        [SerializeField] private InputActionReference _sprintAction;
        [SerializeField] private InputActionReference _dashAction;
        [SerializeField] private InputActionReference _crouchAction;

        [Header("Combat Actions")]
        [SerializeField] private InputActionReference _shootAction;
        [SerializeField] private InputActionReference _reloadAction;
        [SerializeField] private InputActionReference _aim;
        [SerializeField] private InputActionReference _changeWeapon;
        [SerializeField] private InputActionReference _flashlight;

        private ControlSchemeTracker _controlSchemeTracker = null;
        private bool _jumpPressed;
        private bool _dashPressed;

        public event UnityAction OnFlashlightPerformed = null;

        public Vector2 Move { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool IsLookInputFromMouse { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public InputAction ShootAction { get => _shootAction.action; }
        public InputAction ReloadAction { get => _reloadAction.action; }
        public InputAction Aim { get => _aim.action; }
        public InputAction ChangeWeapon { get => _changeWeapon.action; }

        private void Awake()
        {
            _controlSchemeTracker = FindAnyObjectByType<ControlSchemeTracker>();
        }

        private void OnEnable()
        {
            _moveAction.action.Enable();
            _lookAction.action.Enable();
            _jumpAction.action.Enable();
            _sprintAction.action.Enable();
            _dashAction.action.Enable();
            _crouchAction.action.Enable();
            _shootAction.action.Enable();
            _reloadAction.action.Enable();
            _aim.action.Enable();
            _changeWeapon.action.Enable();
            _flashlight.action.Enable();

            _jumpAction.action.performed += OnJumpPressed;
            _jumpAction.action.canceled += OnJumpReleased;
            _dashAction.action.performed += OnDashPressed;
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();
            _lookAction.action.Disable();
            _jumpAction.action.Disable();
            _dashAction.action.Disable();
            _crouchAction.action.Disable();
            _shootAction.action.Disable();
            _reloadAction.action.Disable();
            _aim.action.Disable();
            _changeWeapon.action.Disable();
            _flashlight.action.Disable();

            _jumpAction.action.performed -= OnJumpPressed;
            _jumpAction.action.canceled -= OnJumpReleased;
            _dashAction.action.performed -= OnDashPressed;

            Move = Vector2.zero;
            LookInput = Vector2.zero;
            _jumpPressed = false;
            _dashPressed = false;
            JumpHeld = false;
            SprintHeld = false;
            CrouchHeld = false;
        }

        private void Update()
        {
            LookInput = _lookAction.action.ReadValue<Vector2>();
            IsLookInputFromMouse = _controlSchemeTracker.IsKeyboardMouse;
            Move = _moveAction.action.ReadValue<Vector2>();
            SprintHeld = _sprintAction.action.IsPressed();
            CrouchHeld = _crouchAction.action.IsPressed();

            if (_flashlight.action.WasPerformedThisFrame())
            {
                OnFlashlightPerformed?.Invoke();
            }
        }

        public bool ConsumeJumpPressed()
        {
            bool pressed = _jumpPressed;
            _jumpPressed = false;

            return pressed;
        }

        private void OnJumpPressed(InputAction.CallbackContext context)
        {
            _jumpPressed = true;
            JumpHeld = true;
        }

        private void OnJumpReleased(InputAction.CallbackContext context)
        {
            JumpHeld = false;
        }

        public bool ConsumeDashPressed()
        {
            bool pressed = _dashPressed;
            _dashPressed = false;

            return pressed;
        }

        private void OnDashPressed(InputAction.CallbackContext context)
        {
            _dashPressed = true;
        }
    }
}
